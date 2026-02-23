const { SerialPort } = require('serialport');
const fs = require('fs');

const port = new SerialPort({
    path: 'COM6',
    baudRate: 2400,
    dataBits: 8,
    parity: 'none',
    stopBits: 1
});

const STX = 0x02;
const ETX = 0x03;
const CMD_STATUS = [0x30, 0x31, 0x36];

function sendCommand(cmd) {
    const frame = [STX, ...cmd, ETX];
    let lrc = 0;
    for (let i = 1; i < frame.length; i++) lrc ^= frame[i];
    frame.push(lrc);
    const parityFrame = frame.map(b => {
        let ones = 0;
        let temp = b & 0x7F;
        for (let j = 0; j < 7; j++) if ((temp >> j) & 1) ones++;
        if (ones % 2 !== 0) return temp | 0x80;
        return temp;
    });
    port.write(Buffer.from(parityFrame));
}

let buffer = Buffer.alloc(0);
let log = '';

function appendLog(line) {
    console.log(line);
    log += line + '\n';
}

port.on('open', () => {
    setInterval(() => sendCommand(CMD_STATUS), 1000);
});

port.on('data', (data) => {
    const cleanData = Buffer.alloc(data.length);
    for (let i = 0; i < data.length; i++) cleanData[i] = data[i] & 0x7F;
    buffer = Buffer.concat([buffer, cleanData]);

    while (buffer.length >= 72) {
        const stxIdx = buffer.indexOf(STX);
        if (stxIdx === -1) { buffer = Buffer.alloc(0); break; }
        if (stxIdx > 0) { buffer = buffer.subarray(stxIdx); continue; }

        const frame = buffer.subarray(0, 72);
        if (frame[70] === ETX) {
            appendLog('\n--- PACKET DETECTED ---');
            let header = 'IDX: ';
            let hex = 'HEX: ';
            let chr = 'CHR: ';

            for (let i = 0; i < frame.length; i++) {
                const sIdx = i.toString().padStart(2, '0');
                const sHex = frame[i].toString(16).toUpperCase().padStart(2, '0');
                const sChr = (frame[i] >= 32 && frame[i] <= 126) ? String.fromCharCode(frame[i]).padStart(2, ' ') : '..';

                header += sIdx + ' ';
                hex += sHex + ' ';
                chr += sChr + ' ';

                if ((i + 1) % 15 === 0 || i === frame.length - 1) {
                    appendLog(header);
                    appendLog(hex);
                    appendLog(chr);
                    appendLog('');
                    header = 'IDX: ';
                    hex = 'HEX: ';
                    chr = 'CHR: ';
                }
            }
            fs.writeFileSync('denom_log.txt', log);
            process.exit(0);
        } else {
            buffer = buffer.subarray(1);
        }
    }
});
