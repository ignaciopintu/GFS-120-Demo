const express = require('express');
const cors = require('cors');
const path = require('path');
const os = require('os');
const serial = require('./serialManager');
const parser = require('./parser/denomination16.js');

const app = express();
const port = process.env.SERVER_PORT || 8080;
const serialPortName = process.env.SERIAL_PORT || (os.platform() === 'linux' ? '/dev/ttyUSB0' : 'COM6');
const serialBaud = parseInt(process.env.SERIAL_BAUD || '2400');
const isSimulation = process.env.SIMULATE_GFS120 === 'true';

// STATE
const State = {
    uiStateText: "Iniciando...",
    lastPacket: [],
    conteoArray: [], // Legacy compat
    piezas: { 20000: 0, 10000: 0, 2000: 0, 1000: 0, 500: 0, 200: 0, 100: 0, 50: 0, 20: 0 },
    parcial: { 20000: 0, 10000: 0, 2000: 0, 1000: 0, 500: 0, 200: 0, 100: 0, 50: 0, 20: 0 },
    snap: { 20000: 0, 10000: 0, 2000: 0, 1000: 0, 500: 0, 200: 0, 100: 0, 50: 0, 20: 0 }
};

app.use(cors());
app.use(express.static(path.join(__dirname, 'public')));
app.use(express.json());

// --- SERIAL INIT ---
if (!isSimulation) {
    serial.init({ portName: serialPortName, baudRate: serialBaud }, (packet) => {
        // Callback for full frames
        const parsed = parser.parseDenom16(packet);
        if (parsed) {
            updateState(parsed, packet);
        } else {
            console.log(`[SERVER] Packet received but INVALID (See Parser Warns)`);
        }
    });
} else {
    console.log('[SIM] Running in Simulation Mode');
}

// --- LOGIC ---
function updateState(result, rawPacket) {
    // Log success so user sees it working in terminal
    process.stdout.write('+'); // Heartbeat for valid frame

    // rawPacket for debug
    State.lastPacket = Array.from(rawPacket);
    State.conteoArray = State.lastPacket.slice(7, 31); // Legacy view

    // UI Text
    switch (result.state) {
        case 0x50: State.uiStateText = "Esperando billetes..."; break;
        case 0x51: State.uiStateText = "Contando..."; break;
        case 0x52: State.uiStateText = "Pausa / Start Request"; break;
        default: State.uiStateText = `Estado: ${result.state}`;
    }

    // Update Counts
    // result.counts has new snapshots
    // Logic: if all zero, commit previous to parcial? 
    // Simplified accumulation logic:
    // Total = SavedParcial + CurrentSnap

    // Check if new batch (all zero)
    const allZero = Object.values(result.counts).every(v => v === 0);
    if (allZero) {
        // Commit current totals to parcial
        // Wait, if all are zero, it implies reset or idle?
        // Logic from C# was complicated. 
        // Let's implement basics:
        // Always update snap
        State.snap = result.counts;
    } else {
        State.snap = result.counts;
    }

    // Re-calc Totals
    // Simple version: Total = Parcial + Snap
    for (const k in State.snap) {
        State.piezas[k] = State.parcial[k] + State.snap[k];
    }
}

// --- ENDPOINTS ---
app.post('/api/start', (req, res) => {
    logReq('START');
    if (isSimulation) return res.json({ status: 'OK [SIM]' });
    const sent = serial.sendCommand([0x30, 0x31, 0x34]); // 014
    res.json({ status: sent ? 'OK' : 'ERROR' });
});

app.post('/api/reset', (req, res) => {
    logReq('RESET');
    // Clear logic in memory
    resetCounters();
    if (isSimulation) return res.json({ status: 'OK [SIM]' });
    const sent = serial.sendCommand([0x30, 0x31, 0x30]); // 010
    res.json({ status: sent ? 'OK' : 'ERROR' });
});

app.post('/api/mode-mix', (req, res) => {
    logReq('MODE MIX');
    if (isSimulation) return res.json({ status: 'OK [SIM]' });
    const sent = serial.sendCommand([0x30, 0x31, 0x32]); // 012
    res.json({ status: sent ? 'OK' : 'ERROR' });
});

app.post('/api/mode-cnt', (req, res) => {
    logReq('MODE CNT');
    if (isSimulation) return res.json({ status: 'OK [SIM]' });
    const sent = serial.sendCommand([0x30, 0x31, 0x37]); // 017
    res.json({ status: sent ? 'OK' : 'ERROR' });
});

app.get('/api/status', (req, res) => {
    const t = getTotals();
    res.json({
        estado: State.uiStateText,
        total: t.importe.toLocaleString('es-AR'),
        piezas: t.piezas,
        detalles: Object.keys(State.piezas).map(k => ({
            den: k,
            cant: State.piezas[k],
            imp: State.piezas[k] * parseInt(k)
        }))
    });
});

// Debug
app.get('/api/debug-packet', (req, res) => {
    res.json({
        packet: State.lastPacket.map((v, i) => ({ index: i, valor: v, ascii: String.fromCharCode(v) })),
        length: State.lastPacket.length
    });
});
app.get('/api/debug-conteo', (req, res) => {
    res.json({ conteo: State.conteoArray.map((v, i) => ({ index: i, valor: v, ascii: String.fromCharCode(v) })) });
});


// Helpers
function resetCounters() {
    for (let k in State.piezas) State.piezas[k] = 0;
    for (let k in State.parcial) State.parcial[k] = 0;
    for (let k in State.snap) State.snap[k] = 0;
    State.uiStateText = "Reseteado";
}

function getTotals() {
    let piezas = 0;
    let importe = 0;
    for (let k in State.piezas) {
        let count = State.piezas[k];
        piezas += count;
        importe += count * parseInt(k);
    }
    return { piezas, importe };
}

function logReq(name) {
    const ts = new Date().toISOString().replace('T', ' ').split('.')[0];
    console.log(`[${ts}] API: ${name}`);
}

// HELPERS END

// POLLING
// POLLING
setInterval(() => {
    if (!isSimulation) {
        serial.sendCommand([0x30, 0x31, 0x36]); // 016 Status Request
    }
}, 800); // 800ms (Slower for 2400 baud stability)

// ... endpoint code ...

// Logic helper logs
function updateState(result, rawPacket) {
    // rawPacket for debug
    State.lastPacket = Array.from(rawPacket);
    State.conteoArray = State.lastPacket.slice(7, 31); // Legacy view

    // LOG SUCCESS for user visibility
    console.log(`[PARSER] Frame Valid! State: ${result.state.toString(16)}`);
}

app.listen(port, () => {
    console.log(`[SERVER] Running on port ${port}`);
    console.log(`[CONFIG] Serial: ${serialPortName} @ ${serialBaud}`);
});
