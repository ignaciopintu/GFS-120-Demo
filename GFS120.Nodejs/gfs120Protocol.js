/**
 * GFS-120 Serial Protocol Engine
 * Low-level communication: framing, LRC, ACK/NAK, reconnect
 * 
 * Protocol: STX + DATA + ETX + LRC (XOR bytes[1..n-2])
 * Serial:   2400 baud, 7 data bits, Even parity, 1 stop bit
 */
const { SerialPort } = require('serialport');
const EventEmitter = require('events');

// Protocol constants
const STX = 0x02;
const ETX = 0x03;
const ACK = 0x06;
const NAK = 0x15;
const FRAME_LENGTH = 72;

// GFS120 Command definitions (ASCII bytes)
const CMD = {
    RESET: [0x30, 0x31, 0x30], // "010"
    MODE_DD: [0x30, 0x31, 0x31], // "011"
    MODE_MIX: [0x30, 0x31, 0x32], // "012"
    REMOTE_CANCEL: [0x30, 0x31, 0x33], // "013"
    START_COUNT: [0x30, 0x31, 0x34], // "014"
    CLEAR_RESULTS: [0x30, 0x31, 0x35], // "015"
    STATUS: [0x30, 0x31, 0x36], // "016"
    MODE_CNT: [0x30, 0x31, 0x37], // "017"
};

/**
 * Build batch command bytes.
 * If batchSize is 0 or not provided, returns default CMD.START_COUNT ("014").
 * In CNT mode (Pág. 9): Length = "04", Command = '4', Count = 3 digits -> "044" + countStr (e.g. "044010")
 * In DD and MIX mode: Length = "25", Command = '4', 7 denoms + 1 count -> "254" + countStr.repeat(8)
 */
function buildBatchCommand(batchSize = 0, mode = 'DD') {
    const size = parseInt(batchSize, 10);
    if (!size || size <= 0) {
        return CMD.START_COUNT; // [0x30, 0x31, 0x34] ("014")
    }
    const countStr = String(Math.min(Math.max(size, 1), 999)).padStart(3, '0');
    // Pattern B (Pág. 9 & 16 Glory Level 2.5):
    // Length = "25", Command = '4', 7 bill types (21 bytes) + count data (3 bytes) = 24 digits payload + 1 ('4') = 25 bytes
    // In DD: sets denomination batch limits
    // In CNT: sets count data batch limit (Glory manual Pág. 9)
    // In MIX: sets denomination and total batch limit
    const cmdStr = `254${countStr.repeat(8)}`;
    return Array.from(Buffer.from(cmdStr, 'ascii'));
}

// Human-readable command names for logging
const CMD_NAMES = {
    '303130': 'RESET',
    '303131': 'MODE_DD',
    '303132': 'MODE_MIX',
    '303133': 'REMOTE_CANCEL',
    '303134': 'START_COUNT',
    '303135': 'CLEAR_RESULTS',
    '303136': 'STATUS',
    '303137': 'MODE_CNT',
};

function getCommandName(cmdBytes) {
    const hex = Buffer.from(cmdBytes).toString('hex');
    if (CMD_NAMES[hex]) return CMD_NAMES[hex];
    const ascii = Buffer.from(cmdBytes).toString('ascii');
    if (ascii.startsWith('044') || ascii.startsWith('254') || ascii.startsWith('284') || ascii.startsWith('524')) {
        const batchNum = ascii.substring(3, 6);
        return `BATCH_COUNT(${parseInt(batchNum, 10)})`;
    }
    return `UNKNOWN(${hex})`;
}

class GFS120Protocol extends EventEmitter {
    constructor() {
        super();
        this.port = null;
        this.portName = '';
        this.baudRate = 2400;
        this.isConnected = false;
        this.buffer = Buffer.alloc(0);
        this.reconnectTimer = null;
        this.reconnectAttempts = 0;
        this.lastRxTime = 0;

        // ACK waiting state
        this._ackResolve = null;
        this._ackTimer = null;

        // Command queue to prevent overlapping writes
        this._cmdQueue = [];
        this._cmdBusy = false;
    }

    /**
     * Initialize and connect to serial port
     */
    init(config) {
        this.portName = config.portName;
        this.baudRate = config.baudRate || 2400;
        this._connect();
    }

    _connect() {
        if (this.port && this.port.isOpen) return;

        this.reconnectAttempts++;
        console.log(`[SERIAL] Connecting to ${this.portName} @ ${this.baudRate} baud (7E1)... (attempt ${this.reconnectAttempts})`);

        try {
            this.port = new SerialPort({
                path: this.portName,
                baudRate: this.baudRate,
                dataBits: 7,
                parity: 'even',
                stopBits: 1,
                autoOpen: false
            });
        } catch (e) {
            console.error(`[SERIAL] Creation error: ${e.message}`);
            this._scheduleReconnect();
            return;
        }

        this.port.open((err) => {
            if (err) {
                console.error(`[SERIAL] Open error: ${err.message}`);
                this.port = null;
                this.isConnected = false;
                this._scheduleReconnect();
                return;
            }
            this.reconnectAttempts = 0;
            this.isConnected = true;
            this.buffer = Buffer.alloc(0);
            console.log(`[SERIAL] ✅ Connected to ${this.portName} (7E1, ${this.baudRate} baud)`);
            this.emit('connected');
        });

        this.port.on('data', (data) => this._handleData(data));
        this.port.on('close', () => this._handleClose());
        this.port.on('error', (err) => this._handleError(err));
    }

    // ─── RX Processing ─────────────────────────────────────────

    _handleData(data) {
        this.lastRxTime = Date.now();
        // Note: at 2400 baud, data arrives byte-by-byte
        // We do NOT log individual bytes — only complete frames (see _processBuffer)

        // Check for ACK/NAK (single-byte responses)
        for (let i = 0; i < data.length; i++) {
            if (data[i] === ACK) {
                console.log(`[RX] ✅ ACK received`);
                this._resolveAck(true);
                this.emit('ack');
            } else if (data[i] === NAK) {
                console.log(`[RX] ❌ NAK received`);
                this._resolveAck(false);
                this.emit('nak');
            }
        }

        // Accumulate into buffer for frame processing
        this.buffer = Buffer.concat([this.buffer, data]);
        this._processBuffer();
    }

    _processBuffer() {
        while (this.buffer.length > 0) {
            // Skip standalone ACK/NAK bytes
            if (this.buffer[0] === ACK || this.buffer[0] === NAK) {
                this.buffer = this.buffer.subarray(1);
                continue;
            }

            // Find STX
            const stxIdx = this.buffer.indexOf(STX);
            if (stxIdx === -1) {
                // No frame start found — discard
                this.buffer = Buffer.alloc(0);
                return;
            }

            // Discard garbage before STX
            if (stxIdx > 0) {
                this.buffer = this.buffer.subarray(stxIdx);
            }

            // Find ETX after STX
            const etxIdx = this.buffer.indexOf(ETX, 1);
            if (etxIdx === -1) {
                // Incomplete frame — wait for more data
                if (this.buffer.length > 200) {
                    console.warn(`[SERIAL] Buffer overflow (${this.buffer.length} bytes), flushing`);
                    this.buffer = Buffer.alloc(0);
                }
                return;
            }

            // Frame = STX...ETX + 1 byte LRC
            const frameEnd = etxIdx + 2;
            if (this.buffer.length < frameEnd) return; // Wait for LRC byte

            const frame = this.buffer.subarray(0, frameEnd);

            // Validate LRC: XOR of bytes[1] through bytes[n-2] (inclusive of ETX)
            let calcLrc = 0;
            for (let i = 1; i < frame.length - 1; i++) {
                calcLrc ^= frame[i];
            }

            if (calcLrc === frame[frame.length - 1]) {
                // Full status/count frame (33 bytes or 72 bytes) — emit without excessive logging
                if (frame.length === FRAME_LENGTH || frame.length === 33) {
                    this.emit('frame', frame);
                } else {
                    console.log(`[RX] Valid frame (${frame.length} bytes): ${frame.toString('hex').toUpperCase()}`);
                    this.emit('frame', frame);
                }

                // A data response also counts as implicit ACK
                this._resolveAck(true);
            } else {
                console.warn(`[RX] Bad LRC! Calc=0x${calcLrc.toString(16).toUpperCase()} Recv=0x${frame[frame.length - 1].toString(16).toUpperCase()}`);
            }

            this.buffer = this.buffer.subarray(frameEnd);
        }
    }

    // ─── TX: Send Commands ─────────────────────────────────────

    /**
     * Build and send a framed command: STX + cmdBytes + ETX + LRC
     * Returns a promise that resolves after the write + mandatory delay
     */
    async sendCommand(cmdBytes) {
        return new Promise((resolve) => {
            const cmdHex = Buffer.from(cmdBytes).toString('hex');

            // PREVENT QUEUE BLOAT: If this is a STATUS command and we already have 
            // one in the queue, don't add another one.
            if (cmdHex === '303136') { // "016" = STATUS
                const hasPendingStatus = this._cmdQueue.some(c => Buffer.from(c.cmdBytes).toString('hex') === '303136');
                if (hasPendingStatus) {
                    // console.log('[SERIAL] ⏩ Skipping duplicate STATUS poll');
                    resolve(true);
                    return;
                }
            }

            // SAFETY: If the queue for some reason gets too long (e.g. machine disconnected)
            // discard old commands to maintain responsiveness.
            if (this._cmdQueue.length > 5) {
                console.warn(`[SERIAL] Queue too long (${this._cmdQueue.length}). Discarding oldest command.`);
                const oldest = this._cmdQueue.shift();
                if (oldest) oldest.resolve(false);
            }

            this._cmdQueue.push({ cmdBytes, resolve });
            this._processQueue();
        });
    }

    async _processQueue() {
        if (this._cmdBusy || this._cmdQueue.length === 0) return;
        this._cmdBusy = true;

        const { cmdBytes, resolve } = this._cmdQueue.shift();

        if (!this.isConnected || !this.port || !this.port.isOpen) {
            this._cmdBusy = false;
            resolve(false);
            this._processQueue();
            return;
        }

        // Build frame
        const frame = [STX, ...cmdBytes, ETX];
        let lrc = 0;
        for (let i = 1; i < frame.length; i++) lrc ^= frame[i];
        frame.push(lrc);

        const buf = Buffer.from(frame);
        const cmdName = getCommandName(cmdBytes);

        // Don't log STATUS polling (too noisy)
        if (cmdName !== 'STATUS') {
            console.log(`[TX] ${cmdName} → ${buf.toString('hex').toUpperCase()}`);
        }

        this.port.write(buf);

        // Mandatory 400ms delay after write (from C# reference: Thread.Sleep(400))
        await this._sleep(400);

        this._cmdBusy = false;
        resolve(true);

        // Process next queued command
        this._processQueue();
    }

    /**
     * Send command and wait for ACK (0x06) or data response (STX frame)
     * Retries up to `maxRetries` times if no ACK received within `timeoutMs`
     */
    async sendCommandWithAck(cmdBytes, { timeoutMs = 2000, maxRetries = 3 } = {}) {
        const cmdName = getCommandName(cmdBytes);

        for (let attempt = 1; attempt <= maxRetries; attempt++) {
            if (attempt > 1) {
                console.log(`[TX] ${cmdName} retry ${attempt}/${maxRetries}...`);
            }

            const ackReceived = await this._sendAndWaitAck(cmdBytes, timeoutMs);

            if (ackReceived) {
                if (attempt > 1) {
                    console.log(`[TX] ${cmdName} ✅ ACK on attempt ${attempt}`);
                }
                return true;
            }

            console.warn(`[TX] ${cmdName} ⏳ No ACK after ${timeoutMs}ms (attempt ${attempt}/${maxRetries})`);
        }

        console.error(`[TX] ${cmdName} ❌ FAILED after ${maxRetries} attempts`);
        return false;
    }

    _sendAndWaitAck(cmdBytes, timeoutMs) {
        return new Promise(async (resolve) => {
            // Set up ACK listener
            this._ackResolve = resolve;

            this._ackTimer = setTimeout(() => {
                this._ackResolve = null;
                resolve(false);
            }, timeoutMs);

            // Send the command
            const sent = await this.sendCommand(cmdBytes);
            if (!sent) {
                clearTimeout(this._ackTimer);
                this._ackResolve = null;
                resolve(false);
            }
        });
    }

    _resolveAck(result) {
        if (this._ackResolve) {
            clearTimeout(this._ackTimer);
            const resolve = this._ackResolve;
            this._ackResolve = null;
            resolve(result);
        }
    }

    // ─── Connection Management ─────────────────────────────────

    _handleClose() {
        console.warn('[SERIAL] ⚠️ Port closed');
        this.isConnected = false;
        this.port = null;
        this.emit('disconnected');
        this._scheduleReconnect();
    }

    _handleError(err) {
        console.error(`[SERIAL] Error: ${err.message}`);
        this.isConnected = false;
        this.emit('error', err);
        if (this.port && this.port.isOpen) this.port.close();
    }

    _scheduleReconnect() {
        if (this.reconnectTimer) clearTimeout(this.reconnectTimer);
        this.reconnectTimer = setTimeout(() => this._connect(), 3000);
    }

    // ─── Getters ───────────────────────────────────────────────

    getStatus() {
        return {
            connected: this.isConnected,
            port: this.portName,
            lastRxTime: this.lastRxTime
        };
    }

    // ─── Utility ───────────────────────────────────────────────

    _sleep(ms) {
        return new Promise(resolve => setTimeout(resolve, ms));
    }
}

module.exports = { GFS120Protocol, CMD, CMD_NAMES, getCommandName, buildBatchCommand, FRAME_LENGTH, STX, ETX, ACK, NAK };
