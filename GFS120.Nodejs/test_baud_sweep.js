const { SerialPort } = require('serialport');

const portPath = process.env.SERIAL_PORT || '/dev/ttyUSB0';
const baudRates = [2400, 4800, 9600, 19200, 38400, 115200];
const dataBits = [7, 8];
let rateIndex = 0;
let dbIndex = 0;

function testNext() {
    if (dbIndex >= dataBits.length) {
        console.log('[SWEEP] FINISHED. No successful communication.');
        process.exit();
        return;
    }

    if (rateIndex >= baudRates.length) {
        rateIndex = 0;
        dbIndex++;
        if (dbIndex >= dataBits.length) {
            console.log('[SWEEP] FINISHED. No successful communication.');
            process.exit();
            return;
        }
    }

    const currentBaud = baudRates[rateIndex];
    const currentBits = dataBits[dbIndex];

    console.log(`\n[SWEEP] Testing ${portPath} @ ${currentBaud} baud / ${currentBits} data bits...`);

    const port = new SerialPort({
        path: portPath,
        baudRate: currentBaud,
        dataBits: currentBits,
        parity: currentBits === 7 ? 'even' : 'none',
        stopBits: 1
    });

    let found = false;

    port.on('open', () => {
        // Send Status Request (016, 014, 010)
        // 016
        port.write(Buffer.from([0x02, 0x30, 0x31, 0x36, 0x03, 0x34]));

        setTimeout(() => {
            if (!found) {
                port.close(() => {
                    rateIndex++;
                    testNext();
                });
            }
        }, 1500); // 1.5s per test
    });

    port.on('data', (data) => {
        const hex = data.toString('hex').toUpperCase();
        console.log(`[RX] ${hex}`);

        // If we see STX (02) or ACK (06) or NAK (15), it's communicating!
        if (data.includes(0x02) || data.includes(0x06) || data.includes(0x15)) {
            console.log('\n======================================');
            console.log(`FOUND VALID RESPONSE @ ${currentBaud} / ${currentBits}!`);
            console.log(`RX: ${hex}`);
            console.log('======================================\n');
            found = true;
            process.exit(0);
        }
    });

    port.on('error', (err) => {
        console.log(`[ERROR] ${err.message}`);
        if (port.isOpen) port.close();
        rateIndex++;
        testNext();
    });
}

testNext();
