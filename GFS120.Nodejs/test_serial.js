const { SerialPort } = require('serialport');

const portPath = process.env.SERIAL_PORT || '/dev/ttyUSB0';
const baudRate = parseInt(process.env.SERIAL_BAUD || '2400');

console.log(`[TEST] Opening ${portPath} @ ${baudRate}...`);

const port = new SerialPort({
    path: portPath,
    baudRate: baudRate,
    dataBits: 7,
    parity: 'even',
    stopBits: 1
});

port.on('open', () => {
    console.log('[TEST] Port Open. Sending Status Request (016) every 500ms...');
    setInterval(() => {
        // 016 Command: STX(02) '0'(30) '1'(31) '6'(36) ETX(03) LRC(02^30^31^36^03 = 34)
        // 02 30 31 36 03 34
        const cmd = Buffer.from([0x02, 0x30, 0x31, 0x36, 0x03, 0x34]);
        console.log('[TX] 02 30 31 36 03 34');
        port.write(cmd);
    }, 500);
});

port.on('data', (data) => {
    console.log(`[RX] ${data.toString('hex').toUpperCase()}`);
    // Check if we see any '02' (STX)
    if (data.includes(0x02)) {
        console.log('[RX] >>> STX FOUND! Possible valid frame start.');
    }
});

port.on('error', (err) => {
    console.error('[TEST] Error:', err.message);
});
