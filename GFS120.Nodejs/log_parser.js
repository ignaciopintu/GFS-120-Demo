const fs = require('fs');
const content = fs.readFileSync('test_final.log', 'utf16le');
const lines = content.split('\n');

let currentPhase = "";
lines.forEach(line => {
    if (line.includes('PHASE')) {
        currentPhase = line.trim();
        console.log('\n--- ' + currentPhase + ' ---');
    }
    if (line.includes('[TX]')) console.log(line.trim());
    if (line.includes('HEX:')) {
        console.log('  RX ' + line.trim());
        if (line.includes(' 06 ') || line.trim().endsWith(' 06')) console.log('  HIT: ACK FOUND!');
    }
    if (line.includes('Contains:')) console.log('  ' + line.trim());
});
