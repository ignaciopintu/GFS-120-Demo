const { SerialPort } = require('serialport');
const PORT = 'COM6';

async function test(dtr, rts) {
    console.log(`\nTEST: DTR=${dtr} RTS=${rts}`);
    return new Promise(resolve => {
        const port = new SerialPort({
            path: PORT,
            baudRate: 2400,
            dataBits: 8,
            parity: 'none',
            stopBits: 1,
            autoOpen: false
        });

        let buf = Buffer.alloc(0);
        port.on('data', d => buf = Buffer.concat([buf, d]));
        port.on('error', e => console.log('Err:', e.message));

        port.open(err => {
            if (err) { console.log('Open Fail:', err.message); resolve(); return; }

            // Allow time for open
            setTimeout(() => {
                port.set({ dtr, rts }, (err) => {
                    if (err) console.log('Set Err:', err.message);

                    // STATUS command: STX(02) '016' ETX(03) LRC(34)
                    const cmd = Buffer.from([0x02, 0x30, 0x31, 0x36, 0x03, 0x34]);
                    port.write(cmd);
                    console.log('TX:', cmd.toString('hex'));

                    setTimeout(() => {
                        const hex = buf.toString('hex').toUpperCase();
                        console.log('RX:', hex || '(none)');

                        if (buf.length) {
                            if (buf.includes(0x02)) console.log('>> HIT: FOUND STX (02) <<');
                            if (buf.includes(0x06)) console.log('>> HIT: FOUND ACK (06) <<');

                            const inv = Buffer.from(buf.map(b => ~b));
                            console.log('RX INV:', inv.toString('hex').toUpperCase());
                            if (inv.includes(0x02)) console.log('>> HIT: FOUND INVERTED STX <<');
                            if (inv.includes(0x06)) console.log('>> HIT: FOUND INVERTED ACK <<');
                        }
                        port.close(resolve);
                    }, 1500);
                });
            }, 500);
        });
    });
}

(async () => {
    // 1. False/False (Like C# default?)
    await test(false, false);
    // 2. True/True
    await test(true, true);
    // 3. True/False
    await test(true, false);
})();
