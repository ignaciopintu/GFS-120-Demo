/**
 * ESC/POS Printer logic translated from ticket_server.py
 * Handles connecting to a serial printer, line formatting, and printing tickets.
 */
const { SerialPort } = require('serialport');
const unidecode = require('unidecode'); // Need to install this

// ESC/POS Commands
const ESC = Buffer.from([0x1B]);
const GS = Buffer.from([0x1D]);
const INIT = Buffer.concat([ESC, Buffer.from('@')]);
const ALIGN_L = Buffer.concat([ESC, Buffer.from('a'), Buffer.from([0x00])]);
const ALIGN_C = Buffer.concat([ESC, Buffer.from('a'), Buffer.from([0x01])]);
const BOLD_ON = Buffer.concat([ESC, Buffer.from('E'), Buffer.from([0x01])]);
const BOLD_OFF = Buffer.concat([ESC, Buffer.from('E'), Buffer.from([0x00])]);
const SIZE_NORM = Buffer.concat([GS, Buffer.from('!'), Buffer.from([0x00])]);
const SIZE_BIG = Buffer.concat([GS, Buffer.from('!'), Buffer.from([0x11])]);
const CUT_PART = Buffer.concat([GS, Buffer.from('V'), Buffer.from([0x01])]);
const PRINT_LOGO = Buffer.from([0x1C, 0x70, 0x01, 0x00]);

// Config defaults (will be set via config.js)
let PRINTER_PORT = process.env.PRINTER_PORT || 'COM5';
let BAUDRATE = parseInt(process.env.PRINTER_BAUD || '19200');
let CHAR_WIDTH = parseInt(process.env.PAPER_COLS || '32');
let DRY_RUN = process.env.DRY_RUN === '1';

const SLEEP_AFTER_OPEN = parseFloat(process.env.SLEEP_AFTER_OPEN || '0.20') * 1000;
const SLEEP_BETWEEN = parseFloat(process.env.SLEEP_BETWEEN || '0.02') * 1000;
const SLEEP_BEFORE_CUT = parseFloat(process.env.SLEEP_BEFORE_CUT || '0.05') * 1000;

// Text Helpers
function safe_ascii(s) {
    return unidecode(s || "");
}

function wrap_left(text, width = CHAR_WIDTH) {
    const t = safe_ascii(text);
    if (!t) return [""];

    // Simple word wrap
    const words = t.split(' ');
    const lines = [];
    let currentLine = words[0];

    for (let i = 1; i < words.length; i++) {
        const word = words[i];
        if (currentLine.length + word.length + 1 <= width) {
            currentLine += ' ' + word;
        } else {
            lines.push(currentLine);
            currentLine = word;
        }
    }
    lines.push(currentLine);
    return lines.length ? lines : [""];
}

function fmt_money(value) {
    // Basic formatting: 1,234.56
    return Number(value).toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
}

function two_cols(left, right, width = CHAR_WIDTH, sep = " ") {
    const L = safe_ascii(left);
    const R = safe_ascii(right);
    let lw = width - R.length - sep.length;
    if (lw < 1) lw = 1;

    // padEnd ensures the left side fills up to lw characters
    const paddedLeft = L.substring(0, lw).padEnd(lw, ' ');
    return `${paddedLeft}${sep}${R}`;
}

const sleep = (ms) => new Promise(resolve => setTimeout(resolve, ms));

class Printer {
    constructor(port, baud, dry_run) {
        this.dry = dry_run;
        this.preview = [];
        this.ser = null;
        this.isOpen = false;
        this.initPromise = null;

        if (!this.dry) {
            this.initPromise = new Promise((resolve, reject) => {
                this.ser = new SerialPort({
                    path: port,
                    baudRate: baud,
                    autoOpen: false, // We'll open it manually
                });

                this.ser.open((err) => {
                    if (err) {
                        console.error(`[PRINTER] Error opening port ${port}:`, err.message);
                        reject(err);
                        return;
                    }

                    // Equivalent to DTR/RTS true in Python (usually default on open in Node)
                    this.ser.set({ dtr: true, rts: true }, async (err) => {
                        if (err) console.warn('[PRINTER] set dtr/rts error:', err);

                        this.isOpen = true;
                        await sleep(SLEEP_AFTER_OPEN);

                        await this.raw(INIT);
                        await this.raw(SIZE_NORM);
                        await this.raw(ALIGN_L);
                        resolve();
                    });
                });
            });
        } else {
            this.preview.push("[DRY_RUN INIT]");
            this.initPromise = Promise.resolve();
        }
    }

    async raw(data) {
        if (this.dry) return;
        return new Promise((resolve, reject) => {
            if (!this.isOpen) return reject(new Error('Port not open'));
            this.ser.write(data, (err) => {
                if (err) return reject(err);
                resolve();
            });
        });
    }

    async _write_line(ascii_text) {
        if (this.dry) {
            this.preview.push(ascii_text);
        } else {
            // Buffer.from automatically ignores non-ascii if we just write the string
            // But we already use safe_ascii before calling this.
            const data = Buffer.from(ascii_text + "\r\n", 'ascii');
            await this.raw(data);
            if (SLEEP_BETWEEN > 0) {
                await sleep(SLEEP_BETWEEN);
            }
        }
    }

    async center() { await this.raw(ALIGN_C); }
    async left() { await this.raw(ALIGN_L); }
    async bold_on() { await this.raw(BOLD_ON); }
    async bold_off() { await this.raw(BOLD_OFF); }
    async size_big() { await this.raw(SIZE_BIG); }
    async size_norm() { await this.raw(SIZE_NORM); }
    async print_logo_nv() { await this.raw(PRINT_LOGO); }

    async line(text = "") {
        await this._write_line(safe_ascii(text));
    }

    async cut() {
        if (this.dry) {
            this.preview.push("[CUT]");
        } else {
            if (SLEEP_BEFORE_CUT > 0) {
                await sleep(SLEEP_BEFORE_CUT);
            }
            await this.raw(CUT_PART);
        }
    }

    async close() {
        if (this.ser && this.isOpen) {
            return new Promise((resolve) => {
                this.ser.drain(() => {
                    this.ser.close(() => {
                        this.isOpen = false;
                        resolve();
                    });
                });
            });
        }
    }
}

// Ensure init is complete before returning the object
async function createPrinter() {
    const p = new Printer(PRINTER_PORT, BAUDRATE, DRY_RUN);
    await p.initPromise;
    return p;
}

// Set configuration exposed to outside
function setPrinterConfig(config) {
    if (config.port !== undefined) PRINTER_PORT = config.port;
    if (config.baud !== undefined) BAUDRATE = config.baud;
    if (config.cols !== undefined) CHAR_WIDTH = config.cols;
    if (config.dry !== undefined) DRY_RUN = config.dry;
}

async function printTicket(payload) {
    const commerce = payload.commerce || "Panaderia Permaquim";
    const ticket_id = payload.ticket_id || "-";

    let stamp = new Date();
    if (payload.timestamp) {
        const parsed = new Date(payload.timestamp);
        if (!isNaN(parsed)) stamp = parsed;
    }

    // Format: YYYY-MM-DD HH:mm
    const when = `${stamp.getFullYear()}-${String(stamp.getMonth() + 1).padStart(2, '0')}-${String(stamp.getDate()).padStart(2, '0')} ${String(stamp.getHours()).padStart(2, '0')}:${String(stamp.getMinutes()).padStart(2, '0')}`;

    const items = payload.items || [];
    const notes = safe_ascii(payload.notes || "");
    const footer = safe_ascii(payload.footer || "Ticket DEMO - no valido como factura");

    let p;
    try {
        p = await createPrinter();

        await p.center(); await p.bold_on();
        await p.line(commerce.toUpperCase());
        await p.bold_off(); await p.left();

        await p.line(two_cols(`Ticket: ${ticket_id}`, when, CHAR_WIDTH));
        await p.line("-".repeat(CHAR_WIDTH));

        let subtotal = 0.0;
        for (const it of items) {
            const name = String(it.name || "");
            const qty = parseFloat(it.qty || 0);
            const up = parseFloat(it.unit_price || 0);
            const st = qty * up;
            subtotal += st;

            const chunks = wrap_left(name, CHAR_WIDTH);
            for (let i = 0; i < chunks.length; i++) {
                const pref = (i === 0) ? "" : "  ";
                await p.line(pref + chunks[i]);
            }

            const qty_display = Number.isInteger(qty) ? parseInt(qty) : qty;
            const qty_price = `${qty_display} x ${fmt_money(up)}`;
            await p.line(two_cols(qty_price, fmt_money(st), CHAR_WIDTH));
        }

        await p.line("-".repeat(CHAR_WIDTH));

        await p.bold_on();
        await p.line(two_cols("TOTAL", fmt_money(subtotal), CHAR_WIDTH));
        await p.bold_off();

        if (notes) {
            await p.center(); await p.line(notes); await p.left();
        }
        if (footer) {
            await p.center(); await p.line(footer); await p.left();
        }

        await p.line("");
        await p.line("");
        await p.line("");
        await p.cut();

        if (DRY_RUN) {
            console.log(p.preview.join("\n"));
        }
    } catch (e) {
        console.error("Error formatting ticket:", e);
        throw e;
    } finally {
        if (p) await p.close();
    }
    return true;
}

async function printDepositTicket(payload) {
    const amount = parseFloat(payload.amount || 0);
    const currency = payload.currency || "$";
    const txn_id = payload.transaction_id || "-";
    const machine = payload.machine_id || "GFS-120";
    const user = payload.user || "";

    let stamp = new Date();
    if (payload.timestamp) {
        const parsed = new Date(payload.timestamp);
        if (!isNaN(parsed)) stamp = parsed;
    }

    // Format: DD/MM/YYYY
    const date_str = `${String(stamp.getDate()).padStart(2, '0')}/${String(stamp.getMonth() + 1).padStart(2, '0')}/${stamp.getFullYear()}`;
    // Format: HH:MM:SS
    const time_str = `${String(stamp.getHours()).padStart(2, '0')}:${String(stamp.getMinutes()).padStart(2, '0')}:${String(stamp.getSeconds()).padStart(2, '0')}`;

    let p;
    try {
        p = await createPrinter();

        await p.center();
        await p.print_logo_nv();
        if (!DRY_RUN) {
            await sleep(SLEEP_BETWEEN);
        }

        await p.bold_on();
        await p.size_big();
        await p.line("PERMAQUIM");
        await p.size_norm();
        await p.bold_off();

        await p.line("Soluciones para el");
        await p.line("procesamiento de valores");
        await p.line("-".repeat(CHAR_WIDTH));

        await p.size_big();
        await p.bold_on();
        await p.line("COMPROBANTE");
        await p.line("DE DEPOSITO");
        await p.size_norm();
        await p.bold_off();
        await p.line("-".repeat(CHAR_WIDTH));
        await p.left();

        await p.line(two_cols("Fecha:", date_str, CHAR_WIDTH));
        await p.line(two_cols("Hora:", time_str, CHAR_WIDTH));
        await p.line(two_cols("Transaccion:", txn_id, CHAR_WIDTH));
        await p.line(two_cols("Equipo:", machine, CHAR_WIDTH));
        if (user) {
            await p.line(two_cols("Usuario:", user, CHAR_WIDTH));
        }

        await p.line("-".repeat(CHAR_WIDTH));

        await p.center();
        await p.line("MONTO DEPOSITADO:");
        await p.line("");

        await p.size_big();
        await p.bold_on();
        const monto_str = `${currency} ${fmt_money(amount)}`;
        await p.line(monto_str);
        await p.size_norm();
        await p.bold_off();

        await p.line("-".repeat(CHAR_WIDTH));
        await p.left();

        await p.center();
        await p.line("Operacion exitosa.");
        await p.line("Conserve este ticket");
        await p.line("como comprobante.");
        await p.line("");
        await p.line("www.permaquim.com");

        await p.line("");
        await p.line("");
        await p.line("");
        await p.cut();

        if (DRY_RUN) {
            console.log(p.preview.join("\n"));
        }
    } catch (e) {
        console.error("Error formatting deposit ticket:", e);
        throw e;
    } finally {
        if (p) await p.close();
    }
    return true;
}

module.exports = {
    setPrinterConfig,
    printTicket,
    printDepositTicket
};
