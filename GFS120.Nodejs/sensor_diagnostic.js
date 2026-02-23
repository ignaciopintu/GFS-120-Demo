/**
 * GFS-120 Sensor Diagnostic Tool
 * ═══════════════════════════════
 * 
 * Interactive bit-change monitor for empirically mapping physical sensors
 * to their SR3 byte positions.
 * 
 * Usage: node sensor_diagnostic.js
 * 
 * 1. Run this script (server must be stopped first — only one serial user)
 * 2. Cover/uncover sensors one at a time
 * 3. The tool will detect which bit changed and ask you to label it
 * 4. At the end, it prints the correct mapping
 * 
 * Monitors:
 *   SR1 (byte[3]) = Machine State
 *   SR3 (byte[5]) = Sensor flags ← MAIN TARGET
 *   SR4 (byte[6]) = Error flags
 */

const { SerialPort } = require('serialport');
const readline = require('readline');
const fs = require('fs');
const path = require('path');

// ─── Logging Setup ──────────────────────────────────────────
const LOG_FILE = path.join(__dirname, 'sensor_diagnostic.log');
const logStream = fs.createWriteStream(LOG_FILE, { flags: 'a' });

// Override console.log to mirror to file
const originalLog = console.log;
const originalError = console.error;

console.log = (...args) => {
    const msg = args.map(arg => typeof arg === 'object' ? JSON.stringify(arg) : arg).join(' ');
    logStream.write(`[${new Date().toISOString()}] ${msg}\n`);
    originalLog.apply(console, args);
};

console.error = (...args) => {
    const msg = args.map(arg => typeof arg === 'object' ? JSON.stringify(arg) : arg).join(' ');
    logStream.write(`[${new Date().toISOString()}] ERROR: ${msg}\n`);
    originalError.apply(console, args);
};

console.log('--- DIAGNOSTIC SESSION STARTED ---');

// ─── Configuration ─────────────────────────────────────────
const PORT_NAME = 'COM6';
const BAUD_RATE = 2400;
const POLL_INTERVAL_MS = 300;

// Protocol constants
const STX = 0x02;
const ETX = 0x03;
const ACK = 0x06;
const NAK = 0x15;

// STATUS command: "016"
const CMD_STATUS = Buffer.from([STX, 0x30, 0x31, 0x36, ETX]);
const lrc = 0x30 ^ 0x31 ^ 0x36 ^ ETX;
const STATUS_FRAME = Buffer.concat([CMD_STATUS, Buffer.from([lrc])]);

// ─── State ─────────────────────────────────────────────────
let prevSR1 = null;
let prevSR3 = null;
let prevSR4 = null;
let prevFrameBytes = null;
let buffer = Buffer.alloc(0);
let frameCount = 0;

// Sensor mapping results
const sensorMap = {};  // bit -> label
const changeLog = [];  // all detected changes

// ─── Serial setup ──────────────────────────────────────────
const port = new SerialPort({
    path: PORT_NAME,
    baudRate: BAUD_RATE,
    dataBits: 7,
    parity: 'even',
    stopBits: 1,
    autoOpen: false
});

// ─── Readline setup ────────────────────────────────────────
const rl = readline.createInterface({
    input: process.stdin,
    output: process.stdout
});

function ask(question) {
    return new Promise(resolve => rl.question(question, resolve));
}

// ─── Utility ───────────────────────────────────────────────
function toBin(byte) {
    return byte.toString(2).padStart(8, '0');
}

function toHex(byte) {
    return '0x' + byte.toString(16).toUpperCase().padStart(2, '0');
}

function bitDiff(oldVal, newVal) {
    const xor = oldVal ^ newVal;
    const changes = [];
    for (let i = 0; i < 8; i++) {
        if (xor & (1 << i)) {
            const mask = 1 << i;
            const wasSet = (oldVal & mask) !== 0;
            const isSet = (newVal & mask) !== 0;
            changes.push({
                bit: i,
                mask: toHex(mask),
                from: wasSet ? 1 : 0,
                to: isSet ? 1 : 0,
                label: sensorMap[i] || '???'
            });
        }
    }
    return changes;
}

const SR1_NAMES = {
    0x40: 'IDLE',
    0x41: 'IDLE_BILLS',
    0x50: 'WAITING',
    0x51: 'COUNTING',
    0x52: 'START_REQUEST',
};

// ─── Frame parsing ─────────────────────────────────────────
function processFrame(frame) {
    frameCount++;

    // Extract key bytes
    const sr1 = frame[3];  // Machine State
    const sr3 = frame[5];  // Sensor flags
    const sr4 = frame[6];  // Error flags

    // Raw debug: log hex values of first 10 bytes
    const rawHex = Array.from(frame.subarray(0, 10)).map(b => b.toString(16).padStart(2, '0')).join(' ');

    // Log baseline on first frame
    if (prevSR3 === null) {
        console.log(`\n  --- BASELINE INFO ---`);
        console.log(`  Raw (0-9): ${rawHex}`);
        console.log(`  SR1 (Estado):  ${SR1_NAMES[sr1] || toHex(sr1)} (byte[3])`);
        console.log(`  SR3 (Sensores): [${toBin(sr3)}] (${toHex(sr3)}) (byte[5])`);
        console.log(`  SR4 (Errores):  [${toBin(sr4)}] (${toHex(sr4)}) (byte[6])`);
        console.log(`  ---------------------\n`);
    }

    // Monitor for ANY byte change in 3-10 range
    if (prevFrameBytes) {
        for (let i = 3; i <= 10; i++) {
            if (frame[i] !== prevFrameBytes[i]) {
                console.log(`  [CHANGE] Byte[${i}] changed: ${toHex(prevFrameBytes[i])} -> ${toHex(frame[i])} (Raw: ${rawHex})`);
            }
        }
    }
    prevFrameBytes = Buffer.from(frame.subarray(0, 11));

    // ─── SR1 change (machine state) ────────────────────────
    if (prevSR1 !== null && sr1 !== prevSR1) {
        const oldName = SR1_NAMES[prevSR1] || toHex(prevSR1);
        const newName = SR1_NAMES[sr1] || toHex(sr1);
        console.log(`\n  ╔══ SR1 (Estado) CAMBIÓ ═════════════════════════════`);
        console.log(`  ║  ${oldName} (${toHex(prevSR1)}) → ${newName} (${toHex(sr1)})`);
        console.log(`  ╚════════════════════════════════════════════════════\n`);
    }

    // ─── SR3 change (SENSORS — main target) ────────────────
    if (prevSR3 !== null && sr3 !== prevSR3) {
        const changes = bitDiff(prevSR3, sr3);

        console.log(`\n  ╔══ SR3 (SENSORES) CAMBIÓ ══════════════════════════`);
        console.log(`  ║  Antes: [${toBin(prevSR3)}] (${toHex(prevSR3)})`);
        console.log(`  ║  Ahora: [${toBin(sr3)}] (${toHex(sr3)})`);
        console.log(`  ║`);
        for (const c of changes) {
            const arrow = c.to ? '🟢 ACTIVADO' : '🔴 DESACTIVADO';
            console.log(`  ║  Bit ${c.bit} (${c.mask}): ${c.from} → ${c.to}  ${arrow}  [${c.label}]`);
        }
        console.log(`  ╚════════════════════════════════════════════════════\n`);

        // If unmapped bits changed, ask the user
        const unmapped = changes.filter(c => !sensorMap[c.bit]);
        if (unmapped.length > 0) {
            handleSR3Change(unmapped, sr3);
        }
    }

    // ─── SR4 change (errors) ───────────────────────────────
    if (prevSR4 !== null && sr4 !== prevSR4) {
        console.log(`\n  ╔══ SR4 (ERRORES) CAMBIÓ ═══════════════════════════`);
        console.log(`  ║  Antes: [${toBin(prevSR4)}] (${toHex(prevSR4)})`);
        console.log(`  ║  Ahora: [${toBin(sr4)}] (${toHex(sr4)})`);
        console.log(`  ╚════════════════════════════════════════════════════\n`);
    }

    // Update previous values
    prevSR1 = sr1;
    prevSR3 = sr3;
    prevSR4 = sr4;

    // Status line (compact, updates in place)
    const sr1Name = SR1_NAMES[sr1] || toHex(sr1);
    process.stdout.write(`\r  [Frame #${frameCount}] SR1=${sr1Name} SR3=[${toBin(sr3)}] SR4=[${toBin(sr4)}]  `);
}

// ─── Interactive mapping ───────────────────────────────────
let askingUser = false;

async function handleSR3Change(unmappedChanges, currentSR3) {
    if (askingUser) return;  // Don't interrupt an ongoing question
    askingUser = true;

    for (const change of unmappedChanges) {
        console.log(`\n  ┌─────────────────────────────────────────────────┐`);
        console.log(`  │  ❓ Bit ${change.bit} (${change.mask}) ${change.to ? 'SE ACTIVÓ' : 'SE DESACTIVÓ'}`);
        console.log(`  │`);
        console.log(`  │  ¿Qué sensor tocaste?`);
        console.log(`  │   1 = ENTRADA (Hopper/Tolva de entrada)`);
        console.log(`  │   2 = RECHAZO (Reject/Bolsillo de rechazo)`);
        console.log(`  │   3 = BATCH   (Stacker/Bandeja de salida)`);
        console.log(`  │   4 = OTRO    (Describir)`);
        console.log(`  │   0 = SKIP    (No sé / fue involuntario)`);
        console.log(`  └─────────────────────────────────────────────────┘`);

        const answer = await ask('  → Opción: ');

        const labels = {
            '1': 'ENTRADA (Hopper)',
            '2': 'RECHAZO (Reject)',
            '3': 'BATCH (Stacker)',
        };

        if (answer === '0') {
            console.log(`  ⏭  Saltado.`);
        } else if (labels[answer]) {
            sensorMap[change.bit] = labels[answer];
            changeLog.push({
                bit: change.bit,
                mask: change.mask,
                label: labels[answer],
                timestamp: new Date().toISOString()
            });
            console.log(`  ✅ Bit ${change.bit} (${change.mask}) → ${labels[answer]}`);
            printCurrentMap();
        } else if (answer === '4') {
            const desc = await ask('  → Descripción: ');
            sensorMap[change.bit] = desc;
            changeLog.push({
                bit: change.bit,
                mask: change.mask,
                label: desc,
                timestamp: new Date().toISOString()
            });
            console.log(`  ✅ Bit ${change.bit} (${change.mask}) → ${desc}`);
            printCurrentMap();
        }
    }
    askingUser = false;
}

function printCurrentMap() {
    console.log(`\n  ═══ MAPA ACTUAL DE SENSORES ═══════════════════════`);
    for (let i = 0; i < 8; i++) {
        const label = sensorMap[i] || '(sin mapear)';
        const mask = toHex(1 << i);
        console.log(`   Bit ${i} (${mask}): ${label}`);
    }
    console.log(`  ═══════════════════════════════════════════════════\n`);
}

function printFinalReport() {
    console.log(`\n\n`);
    console.log(`  ╔═══════════════════════════════════════════════════╗`);
    console.log(`  ║         REPORTE FINAL DE MAPEO DE SENSORES       ║`);
    console.log(`  ╠═══════════════════════════════════════════════════╣`);
    for (let i = 0; i < 8; i++) {
        const label = sensorMap[i] || '(sin mapear)';
        const mask = toHex(1 << i);
        console.log(`  ║  Bit ${i} (${mask}): ${label.padEnd(38)}║`);
    }
    console.log(`  ╠═══════════════════════════════════════════════════╣`);
    console.log(`  ║  Frames recibidos: ${String(frameCount).padEnd(29)}║`);
    console.log(`  ╚═══════════════════════════════════════════════════╝`);

    // Generate code snippet
    console.log(`\n  ─── Código para gfs120StateMachine.js ───`);
    const entradaBit = Object.keys(sensorMap).find(k => sensorMap[k].includes('ENTRADA'));
    const rechazoBit = Object.keys(sensorMap).find(k => sensorMap[k].includes('RECHAZO'));
    const batchBit = Object.keys(sensorMap).find(k => sensorMap[k].includes('BATCH'));

    if (entradaBit !== undefined) console.log(`  this.HOPPER  = (sr3 & ${toHex(1 << entradaBit)}) !== 0;  // Bit ${entradaBit} = ENTRADA`);
    if (rechazoBit !== undefined) console.log(`  this.REJECT  = (sr3 & ${toHex(1 << rechazoBit)}) !== 0;  // Bit ${rechazoBit} = RECHAZO`);
    if (batchBit !== undefined) console.log(`  this.STACKER = (sr3 & ${toHex(1 << batchBit)}) !== 0;  // Bit ${batchBit} = BATCH`);

    console.log(`\n  ─── Log de cambios ───`);
    for (const entry of changeLog) {
        console.log(`  ${entry.timestamp}: Bit ${entry.bit} (${entry.mask}) = ${entry.label}`);
    }
}

// ─── RX data handler ───────────────────────────────────────
port.on('data', (data) => {
    // Skip ACK/NAK
    for (let i = 0; i < data.length; i++) {
        if (data[i] === ACK || data[i] === NAK) continue;
    }

    buffer = Buffer.concat([buffer, data]);

    // Process complete frames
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

        if (calcLrc === frame[frame.length - 1] && frame.length >= 7) {
            processFrame(frame);
        }

        buffer = buffer.subarray(frameEnd);
    }
});

// ─── Polling ───────────────────────────────────────────────
let pollTimer = null;

function startPolling() {
    pollTimer = setInterval(() => {
        if (port.isOpen) {
            port.write(STATUS_FRAME);
        }
    }, POLL_INTERVAL_MS);
}

// ─── Main ──────────────────────────────────────────────────
console.log(`\n`);
console.log(`  ╔═══════════════════════════════════════════════════╗`);
console.log(`  ║       GFS-120 SENSOR DIAGNOSTIC TOOL              ║`);
console.log(`  ╠═══════════════════════════════════════════════════╣`);
console.log(`  ║  Puerto: ${PORT_NAME.padEnd(40)}║`);
console.log(`  ║  Baud: ${BAUD_RATE}  Data: 7E1                           ║`);
console.log(`  ║                                                   ║`);
console.log(`  ║  Instrucciones:                                   ║`);
console.log(`  ║   1. Esperá a que aparezcan los frames            ║`);
console.log(`  ║   2. Tapá/destapá UN sensor a la vez              ║`);
console.log(`  ║   3. El tool detecta el cambio y te pregunta      ║`);
console.log(`  ║   4. Respondé con 1/2/3 según el sensor           ║`);
console.log(`  ║   5. Presioná Ctrl+C para terminar y ver reporte  ║`);
console.log(`  ╚═══════════════════════════════════════════════════╝\n`);

port.open((err) => {
    if (err) {
        console.error(`  ❌ Error opening port: ${err.message}`);
        process.exit(1);
    }
    console.log(`  ✅ Puerto ${PORT_NAME} abierto. Iniciando polling...\n`);
    startPolling();
});

// Clean exit
process.on('SIGINT', () => {
    console.log('\n\n  ⏹  Deteniendo...');
    clearInterval(pollTimer);
    printFinalReport();
    port.close(() => {
        rl.close();
        process.exit(0);
    });
});

port.on('close', () => {
    console.log('  ⚠️ Puerto cerrado.');
});

port.on('error', (err) => {
    console.error(`  ❌ Error: ${err.message}`);
});
