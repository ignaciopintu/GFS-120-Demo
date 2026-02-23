const { SerialPort } = require('serialport');
const PORT = 'COM6';

async function test(options) {
    const { baudRate, dataBits, parity, stopBits } = options;
    console.log(`\nTEST: ${baudRate} ${dataBits}${parity[0].toUpperCase()}${stopBits}`);
    return new Promise(resolve => {
        const port = new SerialPort({
            path: PORT,
            baudRate, dataBits, parity, stopBits,
            autoOpen: false
        });

        let buf = Buffer.alloc(0);
        port.on('data', d => buf = Buffer.concat([buf, d]));
        port.on('error', e => console.log('Err:', e.message));

        port.open(err => {
            if (err) { console.log('Open Fail:', err.message); resolve(); return; }

            // disable DTR/RTS just in case
            port.set({ dtr: false, rts: false }, () => {
                // STATUS command: STX(02) '016' ETX(03) LRC(34)
                const cmd = Buffer.from([0x02, 0x30, 0x31, 0x36, 0x03, 0x34]);
                port.write(cmd);
                console.log('TX:', cmd.toString('hex'));

                setTimeout(() => {
                    console.log('RX:', buf.toString('hex').toUpperCase());
                    if (buf.length) {
                        // Check raw bytes
                        if (buf.includes(0x02) || buf.includes(0x06)) console.log('HIT: FOUND STX/ACK!');

                        // Check inverted bytes (heuristic for logic inversion)
                        const inv = Buffer.from(buf.map(b => ~b));
                        console.log('RX INV:', inv.toString('hex').toUpperCase());
                        if (inv.includes(0x02) || inv.includes(0x06)) console.log('HIT: MATCH WITH INVERSION!');
                    }
                    port.close(resolve);
                }, 1500);
            });
        });
    });
}

(async () => {
    // 1. 2400 8N1 (Raw bits)
    await test({ baudRate: 2400, dataBits: 8, parity: 'none', stopBits: 1 });
    // 2. 2400 7E1 (Standard)
    await test({ baudRate: 2400, dataBits: 7, parity: 'even', stopBits: 1 });
    // 3. 9600 8N1 (Speed check)
    await test({ baudRate: 9600, dataBits: 8, parity: 'none', stopBits: 1 });
})();
