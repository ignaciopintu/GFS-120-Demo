const { SerialPort } = require('serialport');

let port = null;
let portName = '';
let baudRate = 2400;
let isConnected = false;
let buffer = Buffer.alloc(0);
let parserCallback = null;
let reconnectTimer = null;

const FRAME_LENGTH = 72; // Denomination 16 (Length 2, Data 12)

function init(config, onDataReceived) {
    portName = config.portName;
    baudRate = config.baudRate || 2400;
    parserCallback = onDataReceived;
    connect();
}

function connect() {
    if (port && port.isOpen) return;

    console.log(`[SERIAL] Connecting to ${portName} at ${baudRate} baud...`);

    port = new SerialPort({
        path: portName,
        baudRate: baudRate,
        dataBits: 7,
        parity: 'even',
        stopBits: 1,
        autoOpen: false
    });

    port.open((err) => {
        if (err) {
            console.error(`[SERIAL] Open Error: ${err.message}`);
            scheduleReconnect();
            return;
        }
        console.log(`[SERIAL] Connected to ${portName}`);
        isConnected = true;
    });

    port.on('data', handleData);
    port.on('close', handleClose);
    port.on('error', handleError);
}

function handleData(data) {
    console.log(`[RX RAW] ${data.toString('hex')}`); // Verbose debug enabled
    buffer = Buffer.concat([buffer, data]);

    // Process buffer for complete frames (72 bytes)
    processBuffer();
}

function processBuffer() {
    while (buffer.length >= FRAME_LENGTH) {
        // Look for STX (0x02)
        const stxIndex = buffer.indexOf(0x02);

        if (stxIndex === -1) {
            // No STX in buffer, discard noise but keep last few bytes just in case? 
            // Better to discard all if no STX found to avoid memory leak
            buffer = Buffer.alloc(0);
            return;
        }

        if (stxIndex > 0) {
            // Discard noise before STX
            console.warn(`[SERIAL] Discarding ${stxIndex} noise bytes`);
            buffer = buffer.subarray(stxIndex);
        }

        // Now buffer starts with STX. Check if we have enough length
        if (buffer.length < FRAME_LENGTH) return; // Wait for more data

        // Check ETX (0x03) at expected position (Index 70 for 72-byte frame? Or 71 is LRC?)
        // GFS120 Frame: STX (1) + ... + ETX (1) + LRC (1) = 72 bytes total?
        // User says "Denomination 16 (72-byte frames)".
        // Assuming 72 includes everything.
        // ETX should be at index 70, LRC at 71.

        const packet = buffer.subarray(0, FRAME_LENGTH);
        buffer = buffer.subarray(FRAME_LENGTH); // Remove from buffer

        if (parserCallback) parserCallback(packet);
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
    if (port && port.isOpen) port.close();
}

function scheduleReconnect() {
    if (reconnectTimer) clearTimeout(reconnectTimer);
    reconnectTimer = setTimeout(connect, 5000);
}

function sendCommand(cmdBytes) {
    if (!isConnected || !port) {
        console.warn('[TX] Serial not connected. Command dropped.');
        return false;
    }

    // Wrap command: STX + CMD + ETX + LRC
    const stx = 0x02;
    const etx = 0x03;

    // Frame construction
    const frame = [stx, ...cmdBytes, etx];

    // Calc LRC (XOR from index 1 to end-1)
    let lrc = 0;
    for (let i = 1; i < frame.length; i++) {
        lrc ^= frame[i];
    }
    frame.push(lrc);

    const buf = Buffer.from(frame);
    console.log(`[TX] ${buf.toString('hex').toUpperCase()}`);
    port.write(buf);
    return true;
}

module.exports = { init, sendCommand };
