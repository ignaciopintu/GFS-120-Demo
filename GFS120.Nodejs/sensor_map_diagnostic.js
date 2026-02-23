/**
 * GFS-120 Interactive Sensor Mapper
 * ═════════════════════════════════
 * Role: Telemetry and industrial serial protocol expert.
 * 
 * This script identifies physical sensors by monitoring SR3 (byte 5) in real-time.
 */

const { SerialPort } = require('serialport');
const readline = require('readline');

// ─── CONFIGURATION ──────────────────────────────────────────
const PORT_NAME = 'COM6';
const BAUD_RATE = 2400;
const POLL_INTERVAL_MS = 300;

// Protocol Constants
const STX = 0x02;
const ETX = 0x03;
const STATUS_CMD = Buffer.from([0x30, 0x31, 0x36]); // "016"

// Build Frame: STX + DATA + ETX + LRC
function buildStatusFrame() {
    const frame = [STX, ...STATUS_CMD, ETX];
    let lrc = 0;
    for (let i = 1; i < frame.length; i++) lrc ^= frame[i];
    frame.push(lrc);
    return Buffer.from(frame);
}

// ─── STATE ──────────────────────────────────────────────────
let prevSR3 = null;
let lastChange = null;
const sensorMap = {}; // bit -> label
let buffer = Buffer.alloc(0);

// ─── SERIAL PORT ────────────────────────────────────────────
const port = new SerialPort({
    path: PORT_NAME,
    baudRate: BAUD_RATE,
    dataBits: 7,
    parity: 'even',
    stopBits: 1,
    autoOpen: false
});

// ─── KEYBOARD INTERACTION (RAW MODE) ────────────────────────
readline.emitKeypressEvents(process.stdin);
if (process.stdin.isTTY) {
    process.stdin.setRawMode(true);
}

process.stdin.on('keypress', (str, key) => {
    if (key.ctrl && key.name === 'c') {
        finish();
    }

    const input = str.toUpperCase();
    if (['E', 'R', 'B'].includes(input)) {
        if (!lastChange) {
            console.log(`\n  [!] Presionaste '${input}' pero no se ha detectado ningún cambio de bit todavía.`);
            return;
        }

        const labels = {
            'E': 'SENSOR_ENTRADA (Hopper)',
            'R': 'SENSOR_RECHAZO (Reject)',
            'B': 'SENSOR_BATCH   (Stacker)'
        };

        sensorMap[lastChange.bit] = labels[input];
        console.log(`\n  [OK] Bit ${lastChange.bit} (mask ${lastChange.mask}) asignado a: ${labels[input]}`);
        printSummaryTable();
    }
});

// ─── UTILITIES ──────────────────────────────────────────────
function toBin(byte) {
    return byte.toString(2).padStart(8, '0');
}

function toHex(byte) {
    return '0x' + byte.toString(16).toUpperCase().padStart(2, '0');
}

function getTimestamp() {
    return new Date().toLocaleTimeString();
}

// ─── RX PROCESSING ──────────────────────────────────────────
port.on('data', (data) => {
    buffer = Buffer.concat([buffer, data]);

    while (buffer.length > 0) {
        const stxIdx = buffer.indexOf(STX);
        if (stxIdx === -1) { buffer = Buffer.alloc(0); return; }
        if (stxIdx > 0) buffer = buffer.subarray(stxIdx);

        const etxIdx = buffer.indexOf(ETX, 1);
        if (etxIdx === -1) return;

        const frameEnd = etxIdx + 2;
        if (buffer.length < frameEnd) return;

        const frame = buffer.subarray(0, frameEnd);

        // Validate LRC
        let calcLrc = 0;
        for (let i = 1; i < frame.length - 1; i++) calcLrc ^= frame[i];

        if (calcLrc === frame[frame.length - 1]) {
            if (frame.length >= 6) {
                const sr3 = frame[5];
                processSR3(sr3);
            }
        }
        buffer = buffer.subarray(frameEnd);
    }
});

function processSR3(sr3) {
    if (prevSR3 === null) {
        prevSR3 = sr3;
        console.log(`\n[${getTimestamp()}] BASELINE HEX: ${toHex(sr3)} | BIN: ${toBin(sr3)} | ESTADO INICIAL`);
        return;
    }

    if (sr3 !== prevSR3) {
        const xor = sr3 ^ prevSR3;
        let changedBit = -1;
        for (let i = 0; i < 8; i++) {
            if (xor & (1 << i)) {
                changedBit = i;
                break;
            }
        }

        const mask = toHex(1 << changedBit);
        lastChange = { bit: changedBit, mask, value: (sr3 >> changedBit) & 1 };

        process.stdout.write(`\n[${getTimestamp()}] HEX: ${toHex(sr3)} | BIN: ${toBin(sr3)} | <-- CAMBIO DETECTADO (Bit ${changedBit})`);
        process.stdout.write(`\n    -> Presioná 'E' (Hopper), 'R' (Reject) o 'B' (Batch) para etiquetar... `);

        prevSR3 = sr3;
    }
}

// ─── FINALIZATION ───────────────────────────────────────────
function printSummaryTable() {
    console.log(`\n  ═══ MAPA DE SENSORES ACTUAL ═══════════════════════`);
    for (let i = 0; i < 8; i++) {
        const label = sensorMap[i] || '(desconocido)';
        const mask = toHex(1 << i);
        console.log(`   Bit ${i} (${mask}): ${label}`);
    }
    console.log(`  ═══════════════════════════════════════════════════\n`);
}

function finish() {
    console.log(`\n\n  ⏹  SESIÓN FINALIZADA`);
    console.log(`\n  ─── CONSTANTES RESULTANTES (Copiar en tu código) ───`);

    // Suggesting constants
    const findBit = (label) => Object.keys(sensorMap).find(k => sensorMap[k].includes(label));

    const bits = {
        ENTRADA: findBit('ENTRADA'),
        RECHAZO: findBit('RECHAZO'),
        BATCH: findBit('BATCH')
    };

    if (bits.ENTRADA !== undefined) console.log(`  const SENSOR_ENTRADA = ${toHex(1 << bits.ENTRADA)}; // Bit ${bits.ENTRADA}`);
    if (bits.RECHAZO !== undefined) console.log(`  const SENSOR_RECHAZO = ${toHex(1 << bits.RECHAZO)}; // Bit ${bits.RECHAZO}`);
    if (bits.BATCH !== undefined) console.log(`  const SENSOR_BATCH   = ${toHex(1 << bits.BATCH)};   // Bit ${bits.BATCH}`);

    console.log(`\n  ───────────────────────────────────────────────────`);
    port.close(() => process.exit(0));
}

// ─── MAIN ───────────────────────────────────────────────────
console.clear();
console.log(`
  ╔══════════════════════════════════════════════════════════════╗
  ║       DIAGNÓSTICO DE SENSORES GFS-120 (INTERACTIVO)          ║
  ╠══════════════════════════════════════════════════════════════╣
  ║ Puerto: ${PORT_NAME} | 2400 7E1 | Polling: ${POLL_INTERVAL_MS}ms             ║
  ║                                                              ║
  ║ INSTRUCCIONES:                                               ║
  ║ 1. Tapá/destapá un sensor físicamente.                       ║
  ║ 2. Cuando veas "CAMBIO DETECTADO", presioná:                 ║
  ║    'E' = ENTRADA (Hopper)                                    ║
  ║    'R' = RECHAZO (Reject)                                    ║
  ║    'B' = BATCH/SALIDA (Stacker)                              ║
  ║                                                              ║
  ║ 3. Presioná Ctrl+C para generar el diccionario final.        ║
  ╚══════════════════════════════════════════════════════════════╝
`);

port.open((err) => {
    if (err) {
        console.error(`\n  ❌ ERROR: No se pudo abrir el puerto ${PORT_NAME}.`);
        console.error(`     Asegurate de que ningún otro programa (como server.js) lo esté usando.`);
        process.exit(1);
    }

    console.log(`  ✅ Conectado a ${PORT_NAME}. Esperando cambios...`);

    setInterval(() => {
        if (port.isOpen) port.write(buildStatusFrame());
    }, POLL_INTERVAL_MS);
});
