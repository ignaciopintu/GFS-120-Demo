/**
 * Minimal GFS120 serial test
 * Sends ONE command and captures ALL response bytes for analysis
 */
const { SerialPort } = require('serialport');

const PORT = 'COM6';
const BAUD = 2400;
const STX = 0x02;
const ETX = 0x03;

console.log(`Opening ${PORT} at ${BAUD} baud (7E1)...`);

const port = new SerialPort({
    path: PORT,
    baudRate: BAUD,
    dataBits: 7,
    parity: 'even',
    stopBits: 1,
    autoOpen: false
});

let allBytes = [];
let lastDataTime = 0;

port.on('data', (data) => {
    const now = Date.now();
    for (let i = 0; i < data.length; i++) {
        allBytes.push({ byte: data[i], time: now });
    }
    lastDataTime = now;
});

port.open((err) => {
    if (err) {
        console.error('Failed to open:', err.message);
        process.exit(1);
    }
    console.log('Port opened. Waiting 2 seconds before sending...');

    // Wait 2 seconds to let any buffered data arrive
    setTimeout(() => {
        console.log('\n--- PHASE 1: Capture idle data ---');
        console.log(`Bytes received while idle: ${allBytes.length}`);
        if (allBytes.length > 0) {
            dumpBytes('IDLE', allBytes);
        }
        allBytes = [];

        // Send STATUS command: STX + "016" + ETX + LRC
        const cmd = [0x30, 0x31, 0x36]; // "016"
        sendFramed(cmd, 'STATUS (016)');

        // Wait 1 second for response
        setTimeout(() => {
            console.log('\n--- PHASE 2: Response to STATUS (016) ---');
            dumpBytes('STATUS_RESP', allBytes);
            allBytes = [];

            // Now send RESET: STX + "010" + ETX + LRC
            const reset = [0x30, 0x31, 0x30]; // "010"
            sendFramed(reset, 'RESET (010)');

            setTimeout(() => {
                console.log('\n--- PHASE 3: Response to RESET (010) ---');
                dumpBytes('RESET_RESP', allBytes);
                allBytes = [];

                // Send ModeMIX: STX + "012" + ETX + LRC
                const mix = [0x30, 0x31, 0x32]; // "012"
                sendFramed(mix, 'MODE_MIX (012)');

                setTimeout(() => {
                    console.log('\n--- PHASE 4: Response to MODE_MIX (012) ---');
                    dumpBytes('MIX_RESP', allBytes);
                    allBytes = [];

                    // Send STATUS again
                    sendFramed(cmd, 'STATUS (016) after init');

                    setTimeout(() => {
                        console.log('\n--- PHASE 5: Response to STATUS after init ---');
                        dumpBytes('STATUS2_RESP', allBytes);

                        console.log('\n=== TEST COMPLETE ===');
                        port.close();
                        process.exit(0);
                    }, 1500);
                }, 1500);
            }, 1500);
        }, 1500);
    }, 2000);
});

function sendFramed(cmdBytes, label) {
    const frame = [STX, ...cmdBytes, ETX];
    let lrc = 0;
    for (let i = 1; i < frame.length; i++) lrc ^= frame[i];
    frame.push(lrc);

    const buf = Buffer.from(frame);
    console.log(`[TX] ${label}: ${buf.toString('hex').toUpperCase()}`);
    port.write(buf);
}

function dumpBytes(label, bytes) {
    console.log(`[${label}] ${bytes.length} bytes received:`);
    if (bytes.length === 0) {
        console.log('  (no data)');
        return;
    }

    // Hex dump
    const hexStr = bytes.map(b => b.byte.toString(16).toUpperCase().padStart(2, '0')).join(' ');
    console.log(`  HEX: ${hexStr}`);

    // ASCII dump
    const asciiStr = bytes.map(b => {
        const c = b.byte;
        if (c >= 0x20 && c <= 0x7E) return String.fromCharCode(c);
        if (c === 0x02) return '<STX>';
        if (c === 0x03) return '<ETX>';
        if (c === 0x06) return '<ACK>';
        return `.${c.toString(16)}`;
    }).join('');
    console.log(`  ASCII: ${asciiStr}`);

    // Timing
    if (bytes.length > 1) {
        const firstTime = bytes[0].time;
        const lastTime = bytes[bytes.length - 1].time;
        console.log(`  Duration: ${lastTime - firstTime}ms`);
    }

    // Check for STX
    const hasSTX = bytes.some(b => b.byte === 0x02);
    const hasETX = bytes.some(b => b.byte === 0x03);
    const hasACK = bytes.some(b => b.byte === 0x06);
    console.log(`  Contains: STX=${hasSTX}, ETX=${hasETX}, ACK=${hasACK}`);
}
