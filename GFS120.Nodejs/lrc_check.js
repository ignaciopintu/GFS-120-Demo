const hex = "36 37 50 41 40 40 30 30 30 30 30 30 30 30 30 30 30 30 30 30 30 30 30 30 30 30 30 30 30 30 30 30 30 30 30 30 30 30 30 30 30 30 30 30 30 30 30 30 30 31 30 30 30 30 30 30 30 30 30 30 30 30 30 30 30 30 30 30 30 03";
const bytes = hex.split(' ').map(h => parseInt(h, 16));
let lrc = 0;
for (const b of bytes) lrc ^= b;
console.log('Calculated LRC:', lrc.toString(16).toUpperCase());
