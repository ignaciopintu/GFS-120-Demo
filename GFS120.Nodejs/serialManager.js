const { SerialPort } = require('serialport');

let port = null;
let portName = '';
let baudRate = 2400;
let isConnected = false;
let buffer = Buffer.alloc(0);
let parserCallback = null;
let ackCallback = null;
let reconnectTimer = null;
let reconnectAttempts = 0;
let lastRxTime = 0;

const ACK_BYTE = 0x06;
const STX = 0x02;
const ETX = 0x03;

function init(config, onDataReceived) {
    portName = config.portName;
    baudRate = config.baudRate || 2400;
    parserCallback = onDataReceived;
    connect();
}

function connect() {
    if (port && port.isOpen) return;

    reconnectAttempts++;
    console.log(`[SERIAL] Connecting to ${portName} at ${baudRate} baud... (attempt ${reconnectAttempts})`);

    try {
        port = new SerialPort({
            path: portName,
            baudRate: baudRate,
            dataBits: 7,     // Native 7E1
            parity: 'even',
            stopBits: 1,
            autoOpen: false
        });
    } catch (e) {
        console.error(`[SERIAL] Creation Error: ${e.message}`);
        scheduleReconnect();
        return;
    }

    port.open((err) => {
        if (err) {
            console.error(`[SERIAL] Open Error: ${err.message}`);
            port = null;
            isConnected = false;
            scheduleReconnect();
            return;
        }
        reconnectAttempts = 0;
        isConnected = true;
        buffer = Buffer.alloc(0);
        console.log(`[SERIAL] Connected to ${portName} (Native 7E1)`);
    });

    port.on('data', handleData);
    port.on('close', handleClose);
    port.on('error', handleError);
}

function handleData(data) {
    lastRxTime = Date.now();

    // Log raw data in hex
    const hex = data.toString('hex').toUpperCase();
    console.log(`[RX RAW] ${hex}`);

    // Simplified ACK/Response detection
    if (ackCallback) {
        for (let i = 0; i < data.length; i++) {
            const b = data[i];
            if (b === ACK_BYTE || b === STX) {
                console.log(`[RX] ${b === ACK_BYTE ? 'ACK' : 'Data Response (STX)'} detected`);
                const cb = ackCallback;
                ackCallback = null;
                cb(true);
                break;
            }
        }
    }

    // Accumulate into buffer for frame processing
    buffer = Buffer.concat([buffer, data]);
    processBuffer();
}

function processBuffer() {
    // Process any complete messages in the buffer
    while (buffer.length > 0) {
        // Check for standalone ACK or NAK or other control chars
        // If buffer starts with ACK, consume it
        if (buffer[0] === ACK_BYTE) {
            buffer = buffer.subarray(1);
            continue;
        }

        // Look for STX to start a frame
        const stxIdx = buffer.indexOf(STX);

        if (stxIdx === -1) {
            // No STX found. 
            // Check for raw status bytes (P, Q, R, $, |) to enable "Raw" parsing
            // e.g. 0x50, 0x51, 0x52
            if (buffer.length > 0) {
                // Pass raw data to parser if it looks like status
                if (parserCallback) parserCallback(buffer, 'raw');
                buffer = Buffer.alloc(0); // Consume all
            }
            return;
        }

        // Discard any data before STX
        if (stxIdx > 0) {
            const skipped = buffer.subarray(0, stxIdx);
            // Check if processed as raw?
            if (parserCallback) parserCallback(skipped, 'raw');
            buffer = buffer.subarray(stxIdx);
        }

        // Now buffer[0] == STX. Find ETX.
        const etxIdx = buffer.indexOf(ETX, 1);
        if (etxIdx === -1) {
            // Wait for more data
            if (buffer.length > 200) buffer = Buffer.alloc(0); // Safety
            return;
        }

        // We have STX...ETX. Frame length = ETX position + 2 (for LRC byte after ETX)
        const frameEnd = etxIdx + 2;
        if (buffer.length < frameEnd) return;

        const frame = buffer.subarray(0, frameEnd);

        // Validate LRC
        let calcLrc = 0;
        for (let i = 1; i < frame.length - 1; i++) calcLrc ^= frame[i];

        // If LRC matches, it's a valid frame
        if (calcLrc === frame[frame.length - 1]) {
            console.log(`[RX] VALID FRAME: ${frame.toString('hex').toUpperCase()}`);
            if (parserCallback) parserCallback(frame, 'frame');
        } else {
            console.log(`[RX] Bad LRC Frame: ${frame.toString('hex').toUpperCase()}`);
            // If bad frame but might contain useful info, try raw parsing?
            // Usually bad LRC means garbage.
        }

        buffer = buffer.subarray(frameEnd);
    }
}

function handleClose() {
    console.warn('[SERIAL] Port closed.');
    isConnected = false;
    port = null;
    scheduleReconnect();
}

function handleError(err) {
    console.error(`[SERIAL] Error: ${err.message}`);
    isConnected = false;
    if (port && port.isOpen) port.close();
}

function scheduleReconnect() {
    if (reconnectTimer) clearTimeout(reconnectTimer);
    const delay = 3000;
    reconnectTimer = setTimeout(connect, delay);
}

async function sendCommand(cmdBytes) {
    if (!isConnected || !port || !port.isOpen) {
        return false;
    }

    const frame = [STX, ...cmdBytes, ETX];
    let lrc = 0;
    for (let i = 1; i < frame.length; i++) lrc ^= frame[i];
    frame.push(lrc);

    const buf = Buffer.from(frame);
    console.log(`[TX] ${buf.toString('hex').toUpperCase()}`);
    port.write(buf);

    // C# Alignment: 400ms mandatory delay after writing
    await new Promise(resolve => setTimeout(resolve, 400));
    return true;
}

function sendCommandWithAck(cmdBytes, timeoutMs = 3000) {
    return new Promise(async (resolve) => {
        let resolved = false;

        const timer = setTimeout(() => {
            if (!resolved) {
                ackCallback = null;
                resolve(false);
            }
        }, timeoutMs);

        ackCallback = (received) => {
            resolved = true;
            clearTimeout(timer);
            resolve(received);
        };

        if (!(await sendCommand(cmdBytes))) {
            if (!resolved) {
                resolved = true;
                clearTimeout(timer);
                ackCallback = null;
                resolve(false);
            }
        }
    });
}

function getStatus() {
    return { connected: isConnected, port: portName };
}

function getLastRxTime() {
    return lastRxTime;
}

module.exports = { init, sendCommand, sendCommandWithAck, getStatus, getLastRxTime };
