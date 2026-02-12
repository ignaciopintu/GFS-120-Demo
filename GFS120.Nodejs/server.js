process.on('uncaughtException', (err, origin) => {
    console.error(`\n\n[FATAL] Uncaught Exception: ${err.message}`);
    console.error(`Exception origin: ${origin}`);
    console.error(err.stack);
    process.exit(1);
});

const express = require('express');
const { SerialPort } = require('serialport');
const { ReadlineParser } = require('@serialport/parser-readline');
const os = require('os');
const path = require('path');
const cors = require('cors');

const app = express();
const port = 8080;

app.use(express.static(path.join(__dirname, 'public')));
app.use(cors());
app.use(express.json());

// ==========================================
// 1. HARDWARE CONFIGURATION
// ==========================================
let portName = 'COM6'; // Default Windows
if (os.platform() === 'linux') {
    portName = '/dev/ttyUSB0'; // Default Raspberry Pi
}

console.log(`[INIT] Sistema detectado: ${os.platform()}`);
console.log(`[INIT] Configurando puerto serie: ${portName}`);
// Serial port initialization is handled in connectSerial() function below.

// ==========================================
// 2. STATE VARIABLES (Replicando frm120.cs)
// ==========================================
const State = {
    // Flags de Estado
    WAITING: false,
    COUNTING: false,
    COUNTING_START_REQUEST: false,
    ESTADO_MAQUINA: 0,
    ACK: false,

    // Sensores
    HOPPER: false,
    STACKER: false,
    REJECT: false,
    DISCHARGING_FAILURE: false,
    JAMING_ERROR: false,
    COUNTING_ERROR: false,
    ABNORMAL_DEVICE: false,
    REJECT_FULL: false,
    STACKER_FULL: false,

    // Lógica
    conteoIniciado: false,

    // Contadores Totales
    piezas: {
        20000: 0, 10000: 0, 2000: 0, 1000: 0, 500: 0, 200: 0, 100: 0, 50: 0, 20: 0,
        10: 0, 5: 0, 2: 0 // (Otros)
    },

    // Contadores Parciales (Snapshots del lote actual)
    parcial: {
        20000: 0, 10000: 0, 2000: 0, 1000: 0, 500: 0, 200: 0, 100: 0, 50: 0, 20: 0
    },

    // Snapshots (Valores crudos del paquete actual)
    snap: {
        20000: 0, 10000: 0, 2000: 0, 1000: 0, 500: 0, 200: 0, 100: 0, 50: 0, 20: 0
    },

    // Debug
    lastPacket: [],
    conteoArray: [],

    // UI Feedback
    uiStateText: "Iniciando Node.js..."
};

// Reset Logic
function resetCounters() {
    for (let k in State.piezas) State.piezas[k] = 0;
    for (let k in State.parcial) State.parcial[k] = 0;
    for (let k in State.snap) State.snap[k] = 0;
    State.uiStateText = "Contadores Reseteados";
}


// ==========================================
// 3. SERIAL PROTOCOL HANDLING
// ==========================================

// ==========================================
// 3. SERIAL PROTOCOL HANDLING
// ==========================================

let serial = null;
let reconnectTimer = null;
let incomingBuffer = Buffer.alloc(0);
let receiveTimeout = null;

function connectSerial() {
    if (serial && serial.isOpen) return;

    console.log(`[SERIAL] Intentando conectar a ${portName}...`);
    State.uiStateText = "Conectando al puerto...";

    // Clear old instances
    if (serial) {
        serial.removeAllListeners();
        serial = null; // Important to garbage collect
    }

    try {
        const port = new SerialPort({
            path: portName,
            baudRate: 2400, // C# code uses 2400
            dataBits: 7,
            parity: 'even',
            stopBits: 1,
            autoOpen: false
        });

        // Event: OPEN
        port.open((err) => {
            if (err) {
                console.error(`[SERIAL] Error al abrir: ${err.message}`);
                State.uiStateText = "Error Puerto: " + err.message;
                scheduleReconnect();
                return;
            }
            console.log(`[SERIAL] Puerto ${portName} abierto correctamente.`);
            serial = port;
            State.uiStateText = "Conectado a Glory GFS120";
        });

        // Event: DATA
        port.on('data', (data) => {
            // Append to buffer
            incomingBuffer = Buffer.concat([incomingBuffer, data]);

            // Debounce processing (wait for silence or sufficient data)
            if (receiveTimeout) clearTimeout(receiveTimeout);
            receiveTimeout = setTimeout(() => {
                processBuffer();
            }, 50);
        });

        // Event: CLOSE
        port.on('close', () => {
            console.warn(`[SERIAL] Puerto cerrado.`);
            serial = null;
            State.uiStateText = "Desconectado (Puerto cerrado)";
            scheduleReconnect();
        });

        // Event: ERROR
        port.on('error', (err) => {
            console.error(`[SERIAL] Error de puerto: ${err.message}`);
            State.uiStateText = "Error Puerto: " + err.message;
            if (serial && serial.isOpen) serial.close();
        });

    } catch (err) {
        console.error(`[SERIAL] Excepcion creando puerto: ${err.message}`);
        scheduleReconnect();
    }
}

function scheduleReconnect() {
    console.log(`[SERIAL] Reintentando en 5 segundos...`);
    if (reconnectTimer) clearTimeout(reconnectTimer);
    reconnectTimer = setTimeout(connectSerial, 5000);
}

// Start connection logic
connectSerial();


function processBuffer() {
    if (incomingBuffer.length === 0) return;

    // 1. Detect ACK (0x06) - Single byte often sent alone
    if (incomingBuffer.length === 1 && incomingBuffer[0] === 0x06) {
        State.ACK = true;
        incomingBuffer = Buffer.alloc(0);
        return;
    }

    // 2. Find STX (0x02) - Start of Packet
    const stxIndex = incomingBuffer.indexOf(0x02);
    if (stxIndex === -1) {
        // No start byte found. 
        // If buffer gets too huge with no start byte, clear it to avoid memory leak.
        if (incomingBuffer.length > 512) incomingBuffer = Buffer.alloc(0);
        return;
    }

    // Discard noise before STX
    if (stxIndex > 0) {
        incomingBuffer = incomingBuffer.subarray(stxIndex);
    }

    // Now buffer starts with STX.
    // 3. Find ETX (0x03) - End of Packet
    const etxIndex = incomingBuffer.indexOf(0x03);

    if (etxIndex !== -1) {
        // We have STX ... ETX. 
        // Protocol says LRC follows ETX immediately.
        // So we need: STX ... ETX LRC (one more byte)
        const expectedLength = etxIndex + 2; // (Index of ETX is length-2, +1 for LRC, +1 for 0-index?) No. 
        // Example: 02 30 31 03 99 -> Length 5. ETX at index 3. expectedLength = 3 + 2 = 5. Correct.

        if (incomingBuffer.length >= expectedLength) {
            // Extract Packet
            const packet = incomingBuffer.subarray(0, expectedLength);

            // Remove from buffer
            incomingBuffer = incomingBuffer.subarray(expectedLength);

            // Validate Checksum (LRC)
            validateAndParse(packet);

            // If there is more data, recurse
            if (incomingBuffer.length > 0) processBuffer();
        }
    }
}

function validateAndParse(packet) {
    if (packet.length < 3) return;

    // Calculate LRC
    let lrcCalculated = 0;
    // XOR from Index 1 (after STX) up to Index N-2 (ETX)
    // Packet[Last] is LRC.
    for (let i = 1; i < packet.length - 1; i++) {
        lrcCalculated ^= packet[i];
    }

    const lrcReceived = packet[packet.length - 1];

    if (lrcCalculated === lrcReceived) {
        // Valid packet
        parseData(packet);
    } else {
        console.warn(`[RX] Bad Checksum. Calc: ${lrcCalculated}, Recv: ${lrcReceived}`);
    }
}

function parseData(data) {
    // Save for debug
    State.lastPacket = data.slice(0, 100);

    // Status Parsing
    if (data.length > 3) {
        State.ESTADO_MAQUINA = data[3];

        switch (State.ESTADO_MAQUINA) {
            case 80: // "P"
                State.WAITING = true;
                State.COUNTING = false;
                State.COUNTING_START_REQUEST = false;
                State.uiStateText = "Esperando billetes...";
                break;
            case 81: // "Q"
                State.COUNTING = true;
                State.WAITING = false;
                State.uiStateText = "Contando...";
                break;
            case 82: // "R"
                State.COUNTING_START_REQUEST = true;
                break;
        }
    }

    if (data.length > 6) {
        const flag1 = data[5];
        const flag2 = data[6];

        State.HOPPER = (flag1 & 0x01) !== 0;
        State.STACKER = (flag1 & 0x02) !== 0;
        State.REJECT = (flag1 & 0x04) !== 0;
        State.DISCHARGING_FAILURE = (flag1 & 0x08) !== 0;
        State.REJECT_FULL = (flag1 & 0x10) !== 0;
        State.STACKER_FULL = (flag1 & 0x20) !== 0;

        State.JAMING_ERROR = (flag2 & 0x01) !== 0; // Fixed index from C# conversion
        State.COUNTING_ERROR = (flag2 & 0x02) !== 0;
        State.ABNORMAL_DEVICE = (flag2 & 0x04) !== 0;

        if (State.DISCHARGING_FAILURE || State.ABNORMAL_DEVICE || State.JAMING_ERROR) {
            State.uiStateText = "ERROR / ATASCO";
        }
    }

    // Denomination Parsing (Based on specific offsets from C# code)
    if (data.length >= 46) {
        State.snap[100] = (data[45] - 48);
        State.snap[200] = (data[42] - 48);
        State.snap[500] = (data[39] - 48);
        State.snap[1000] = (data[36] - 48);
        State.snap[2000] = (data[33] - 48);
        State.snap[10000] = (data[30] - 48);
        State.snap[20000] = (data[27] - 48);
        // Others (50, 20) logic wasn't explicit in snippet but usually follows pattern
        // Assuming pattern: 3 bytes apart. 
        // 45->100, 42->200, 39->500, 36->1000, 33->2000, 30->10000, 27->20000
        // What about 50 and 20? 
        // In original C# disabled block: 100(12-14), 50(15-17), 20(18-20). The new one goes backwards?
        // Let's stick strictly to enabled lines 582-588 which only had >100.
        // Wait, C# code had:
        // snapPiezas100 = (datosRecibidos[45] - 48);
        // ...
        // snapPiezas20000 = (datosRecibidos[27] - 48);

        // If the user wants 50 and 20, they likely follow the pattern or exist elsewhere. 
        // I will add placeholders or logic if I can infer it. 
        // 45+3 = 48? 45+something?
        // Let's assume standard pattern for now but only map what was in C#.

        // Update Logic (Accumulation)
        updateCounts();
    }

    // Fill Debug Array
    State.conteoArray = [];
    if (data.length > 7) {
        for (let k = 7; k < data.length && k < 31; k++) { // Capture some bytes
            State.conteoArray.push(data[k]);
        }
    }
}

function updateCounts() {
    // Check if new batch started (all snaps zero)
    const allZero = Object.values(State.snap).every(v => v === 0);

    if (allZero) {
        // Commit current totals to 'parcial' memory
        for (let k in State.snap) {
            State.parcial[k] = State.piezas[k];
        }
    }

    // Update totals: Total = SavedParcial + CurrentSnap
    for (let k in State.snap) {
        State.piezas[k] = State.parcial[k] + State.snap[k];
    }
}

function sendCommand(bytes) {
    if (!serial || !serial.isOpen) {
        console.warn("[TX] Puerto cerrado o inexistente. Comando ignorado.");
        return;
    }

    // Construct Protocol Wrapper
    // STX (0x02) + Bytes + ETX (0x03) + LRC
    const frame = [0x02, ...bytes, 0x03];

    let lrc = 0;
    // LRC calculation excludes STX but includes ETX (Wait, check implementation)
    // C#: for (i = 1; i < buffer.Length - 1; i++) lrc ^= buffer[i];
    // Buffer = STX + CMD + ETX + LRC. 
    // Wait. My processBuffer check said LRC calculated from idx 1 to N-2.
    // So here I should calculate XOR of everything between STX and LRC.

    // Frame so far: 02 [BYTES] 03.
    // Loop from index 1 to Frame.Length-1 (inclusive of ETX)
    for (let i = 1; i < frame.length; i++) {
        lrc ^= frame[i];
    }
    frame.push(lrc);

    // console.log(`[TX] Sending:`, frame);
    serial.write(Buffer.from(frame), (err) => {
        if (err) console.error('[TX] Error:', err.message);
    });
}


// ==========================================
// 4. API ENDPOINTS
// ==========================================

// Helper: Calculate Totals
function getTotals() {
    let piezas = 0;
    let importe = 0;

    for (let denStr in State.piezas) {
        const val = parseInt(denStr);
        const count = State.piezas[denStr];
        piezas += count;
        importe += val * count;
    }

    return { piezas, importe };
}

app.get('/api/status', (req, res) => {
    const t = getTotals();

    res.json({
        estado: State.uiStateText,
        total: t.importe.toLocaleString('es-AR'),
        piezas: t.piezas,
        detalles: [
            { den: "20000", cant: State.piezas[20000], imp: State.piezas[20000] * 20000 },
            { den: "10000", cant: State.piezas[10000], imp: State.piezas[10000] * 10000 },
            { den: "2000", cant: State.piezas[2000], imp: State.piezas[2000] * 2000 },
            { den: "1000", cant: State.piezas[1000], imp: State.piezas[1000] * 1000 },
            { den: "500", cant: State.piezas[500], imp: State.piezas[500] * 500 },
            { den: "200", cant: State.piezas[200], imp: State.piezas[200] * 200 },
            { den: "100", cant: State.piezas[100], imp: State.piezas[100] * 100 },
            { den: "50", cant: State.piezas[50], imp: State.piezas[50] * 50 },
            { den: "20", cant: State.piezas[20], imp: State.piezas[20] * 20 }
        ]
    });
});

app.post('/api/start', (req, res) => {
    // 0x30 ('0'), 0x31 ('1'), 0x34 ('4') -> "014"
    sendCommand([0x30, 0x31, 0x34]);
    res.json({ status: 'OK' });
});

app.post('/api/reset', (req, res) => {
    // "010" -> Reset
    sendCommand([0x30, 0x31, 0x30]);
    resetCounters();
    res.json({ status: 'OK' });
});

app.post('/api/mode-mix', (req, res) => {
    // "012"
    sendCommand([0x30, 0x31, 0x32]);
    res.json({ status: 'OK' });
});

app.post('/api/mode-cnt', (req, res) => {
    // "017"
    sendCommand([0x30, 0x31, 0x37]);
    res.json({ status: 'OK' });
});

// Debug endpoints
app.get('/api/debug-packet', (req, res) => {
    const packet = State.lastPacket.map((val, idx) => ({
        index: idx,
        valor: val,
        ascii: (val >= 32 && val <= 126) ? String.fromCharCode(val) : "?"
    }));
    res.json({ packet, length: State.lastPacket.length });
});

app.get('/api/debug-conteo', (req, res) => {
    const conteo = State.conteoArray.map((val, idx) => ({
        index: idx,
        valor: val,
        ascii: (val >= 32 && val <= 126) ? String.fromCharCode(val) : "?"
    }));
    res.json({ conteo });
});

// ==========================================
// 5. POLLING LOOP
// ==========================================
setInterval(() => {
    // Ask status "016" -> 0x30, 0x31, 0x36
    if (serial) {
        // sendCommand([0x30, 0x31, 0x36]);
    }
}, 300); // 300ms polling

app.listen(port, () => {
    console.log(`[SERVER] Servidor corriendo en http://localhost:${port}`);
    console.log(`[INFO] Carpeta publica: ${path.join(__dirname, 'public')}`);
});
