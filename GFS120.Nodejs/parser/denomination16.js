
function parseDenom16(packet) {
    // Validate STX, ETX, LRC
    if (packet[0] !== 0x02) return null;
    // Expected ETX at length-2 ?
    // If Total 72 bytes: STX(0)..Data..ETX(70)..LRC(71)
    // Verify ETX
    const len = packet.length;
    if (packet[len - 2] !== 0x03) {
        console.warn(`[PARSER] Invalid ETX at ${len - 2}: ${packet[len - 2].toString(16)}`);
        // Proceed cautiously or return null?
        // User requirements say "Invalid frames must be logged and discarded safely"
        return null;
    }

    // Verify LRC
    let calcLrc = 0;
    for (let i = 1; i < len - 1; i++) {
        calcLrc ^= packet[i];
    }
    if (calcLrc !== packet[len - 1]) {
        console.warn(`[PARSER] Bad Checksum. Calc: ${calcLrc}, Recv: ${packet[len - 1]}`);
        return null; // Discard
    }

    // Parse Data
    // Byte 3: Machine State
    const stateByte = packet[3];

    // Status Flags (Indices based on legacy breakdown)
    // Flags are at 5 and 6
    const flag1 = packet[5];
    const flag2 = packet[6];

    // Counts (ASCII - 48)
    // Based on legacy mapping:
    // 20000: idx 27
    // 10000: idx 30
    // 2000: idx 33
    // 1000: idx 36
    // 500: idx 39
    // 200: idx 42
    // 100: idx 45

    // Inferred logic for 50 and 20 if they exist in 72-byte frame?
    // Let's assume standard 3-byte step continues BACKWARDS?
    // 27-3 = 24? 
    // Or FORWARDS?
    // Let's stick to knowns.

    const counts = {
        20000: val(packet[27]),
        10000: val(packet[30]),
        2000: val(packet[33]),
        1000: val(packet[36]),
        500: val(packet[39]),
        200: val(packet[42]),
        100: val(packet[45]),
        // Placeholders for 50, 20 if we find their index.
        50: 0,
        20: 0
    };

    return {
        valid: true,
        state: stateByte,
        flags: { flag1, flag2 },
        counts
    };
}

function val(byte) {
    if (byte >= 48 && byte <= 57) return byte - 48;
    return 0; // or hex? usually ASCII digits 0-9
}

module.exports = { parseDenom16 };
