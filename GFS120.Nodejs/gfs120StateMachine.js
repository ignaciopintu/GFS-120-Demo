/**
 * GFS-120 State Machine
 * Parses 72-byte frames, manages machine state, sensor/error flags,
 * denomination counts, and session accumulation.
 */

const { FRAME_LENGTH } = require('./gfs120Protocol');

// Denomination keys in order (highest to lowest)
const DENOMS = [20000, 10000, 2000, 1000, 500, 200, 100, 50, 20, 10];

// Byte positions in full 72-byte frames (16 denoms)
const DENOM_POSITIONS_72 = {
    20000: 25,
    10000: 28,
    2000: 31,
    1000: 34,
    500: 37,
    200: 40,
    100: 43,
    50: 46,
    20: 49,
    10: 52,
};

// Byte positions in 33-byte frames (8 denoms standard response)
const DENOM_POSITIONS_33 = {
    20000: 7,
    10000: 10,
    2000: 13,
    1000: 16,
    500: 19,
    200: 22,
    100: 25,
    50: 28,
};

// Machine state byte meanings
const MACHINE_STATES = {
    0x40: { name: 'IDLE', text: 'Sin billetes' },
    0x41: { name: 'IDLE_BILLS', text: 'Billetes detectados' },
    0x48: { name: 'DD_WAITING', text: 'Modo DD — Esperando billetes...' },
    0x49: { name: 'DD_COUNTING', text: 'Modo DD — Contando...' },
    0x4A: { name: 'DD_START_REQUEST', text: 'Modo DD — Billetes en tolva' },
    0x50: { name: 'MIX_WAITING', text: 'Esperando billetes (MIX)...' },
    0x51: { name: 'MIX_COUNTING', text: 'Contando (MIX)...' },
    0x52: { name: 'MIX_START_REQUEST', text: 'Billetes en tolva (MIX)' },
    0x53: { name: 'ON_RESET', text: 'Reseteando...' },
    0x60: { name: 'CNT_WAITING', text: 'Modo CNT — Esperando billetes...' },
    0x61: { name: 'CNT_COUNTING', text: 'Modo CNT — Contando...' },
    0x62: { name: 'CNT_START_REQUEST', text: 'Modo CNT — Billetes en tolva' },
};

// Sensor Bit Masks (Confirmed via interactive diagnostic)
const SENSOR_RECHAZO = 0x01; // Bit 0
const SENSOR_BATCH = 0x02; // Bit 1
const SENSOR_ENTRADA = 0x04; // Bit 2
const SENSOR_DISCHARGE_FAIL = 0x08; // Bit 3
const SENSOR_REJECT_FULL = 0x10; // Bit 4
const SENSOR_STACKER_FULL = 0x20; // Bit 5

// Error flags (SR4 = byte[6])
const ERR_JAMING = 0x01;
const ERR_COUNTING = 0x02;
const ERR_ABNORMAL_DEVICE = 0x04;

function emptyDenomMap() {
    const m = {};
    for (const d of DENOMS) m[d] = 0;
    return m;
}

class GFS120StateMachine {
    constructor() {
        // Machine state
        this.sr1 = 0;
        this.sr1Name = 'UNKNOWN';
        this.uiStateText = 'Iniciando...';

        // Sensor flags (SR3 = byte[5])
        this.HOPPER = false;
        this.STACKER = false;
        this.REJECT = false;
        this.DISCHARGING_FAILURE = false;
        this.REJECT_FULL = false;
        this.STACKER_FULL = false;

        // Error flags (SR4 = byte[6])
        this.JAMING_ERROR = false;
        this.COUNTING_ERROR = false;
        this.ABNORMAL_DEVICE = false;

        // Derived state booleans
        this.WAITING = false;
        this.COUNTING = false;
        this.COUNTING_START_REQUEST = false;

        // Session control
        this.counting = false;       // User-initiated session active
        this.machineReady = false;    // Machine passed init sequence
        this.countingFinished = false; // Set true when batch pause + hopper empty
        this.escrowAutoOpened = false; // Set true when escrow was auto-opened after counting
        this.batchLimit = 0;          // 0 = No limit / max machine capacity (200), or 10, 20, 50, 100, etc.
        this.batchReached = false;    // Set true when current batch reaches batchLimit

        // Denomination counts
        this.currentBatch = emptyDenomMap();
        this.sessionTotal = emptyDenomMap();
        this.lastBatchSum = 0;

        // Stats
        this.frameCount = 0;
        this.lastFrameTime = 0;
    }

    /**
     * Process a validated 72-byte frame
     */
    handleFrame(frame) {
        if (frame.length < 7) return;

        this.frameCount++;
        this.lastFrameTime = Date.now();

        // ─── SR1: Machine State (byte[3]) ──────────────────
        const sr1 = frame[3];
        const prevSr1 = this.sr1;
        this.sr1 = sr1;

        const stateInfo = MACHINE_STATES[sr1];
        if (stateInfo) {
            this.sr1Name = stateInfo.name;
            this.uiStateText = stateInfo.text;
        } else {
            this.sr1Name = `UNKNOWN(0x${sr1.toString(16)})`;
            this.uiStateText = `Estado: 0x${sr1.toString(16)} (${String.fromCharCode(sr1)})`;
        }

        // Log state transitions
        if (sr1 !== prevSr1 && prevSr1 !== 0) {
            const fromName = MACHINE_STATES[prevSr1]?.name || `0x${prevSr1.toString(16)}`;
            console.log(`[STATE] ${fromName} → ${this.sr1Name}`);
        }

        // Derived booleans
        this.WAITING = (sr1 === 0x40 || sr1 === 0x48 || sr1 === 0x50 || sr1 === 0x60);
        this.COUNTING = (sr1 === 0x49 || sr1 === 0x51 || sr1 === 0x61);
        this.COUNTING_START_REQUEST = (sr1 === 0x4A || sr1 === 0x52 || sr1 === 0x62);

        // ─── SR3: Sensor Flags (byte[5]) ───────────────────
        const sr3 = frame[5];
        this.REJECT = (sr3 & SENSOR_RECHAZO) !== 0;  // Bit 0 = Reject Pocket
        this.STACKER = (sr3 & SENSOR_BATCH) !== 0;    // Bit 1 = Stacker
        this.HOPPER = (sr3 & SENSOR_ENTRADA) !== 0;  // Bit 2 = Hopper / Input Tray
        this.DISCHARGING_FAILURE = (sr3 & SENSOR_DISCHARGE_FAIL) !== 0; // Bit 3
        this.REJECT_FULL = (sr3 & SENSOR_REJECT_FULL) !== 0;  // Bit 4
        this.STACKER_FULL = (sr3 & SENSOR_STACKER_FULL) !== 0; // Bit 5

        // ─── SR4: Error Flags (byte[6]) ────────────────────
        const sr4 = frame[6];
        this.JAMING_ERROR = (sr4 & ERR_JAMING) !== 0;
        this.COUNTING_ERROR = (sr4 & ERR_COUNTING) !== 0;
        this.ABNORMAL_DEVICE = (sr4 & ERR_ABNORMAL_DEVICE) !== 0;

        // Log errors when they appear
        if (this.hasErrors()) {
            const errors = this.getErrorList();
            console.error(`[ERROR] Machine errors: ${errors.join(', ')}`);
        }

        // ─── Denomination Counts (Frames with data: 33 bytes or 72 bytes) ─────
        if (frame.length >= 33) {
            this._parseDenomCounts(frame);
        }
    }

    /**
     * Parse 3-digit ASCII denomination counts from known byte positions
     */
    _parseDenomCounts(frame) {
        try {
            const positions = frame.length >= 72 ? DENOM_POSITIONS_72 : DENOM_POSITIONS_33;
            const temp = emptyDenomMap();
            let currentSum = 0;

            for (const denom of DENOMS) {
                const pos = positions[denom];
                if (pos !== undefined && pos + 2 < frame.length - 2) {
                    const val = this._read3(frame, pos);
                    temp[denom] = val;
                    currentSum += val;
                }
            }

            // In CNT mode or when total count is in the count data field
            if (frame.length >= 72) {
                const totalCountVal = this._read3(frame, 55);
                if (totalCountVal > currentSum) {
                    currentSum = totalCountVal;
                }
            }

            // Detect machine reset between batches
            if (currentSum < this.lastBatchSum && this.lastBatchSum > 0) {
                console.log(`[ACCUM] Machine batch reset detected (${currentSum} < ${this.lastBatchSum}).`);
                for (const k of DENOMS) {
                    this.sessionTotal[k] += this.currentBatch[k];
                }
            }

            // Update current batch
            for (const k of DENOMS) {
                this.currentBatch[k] = temp[k];
            }
            this.lastBatchSum = currentSum;

            // Check if configured batch limit is reached
            if (this.batchLimit > 0 && currentSum >= this.batchLimit) {
                this.batchReached = true;
            } else {
                this.batchReached = false;
            }

        } catch (e) {
            console.error(`[PARSE] Error parsing denom counts: ${e.message}`);
        }
    }

    _read3(frame, pos) {
        return (frame[pos] - 0x30) * 100 + (frame[pos + 1] - 0x30) * 10 + (frame[pos + 2] - 0x30);
    }

    // ─── Error Checking ────────────────────────────────────

    hasErrors() {
        return this.JAMING_ERROR || this.COUNTING_ERROR || this.ABNORMAL_DEVICE ||
            this.DISCHARGING_FAILURE;
    }

    getErrorList() {
        const errors = [];
        if (this.JAMING_ERROR) errors.push('JAM');
        if (this.COUNTING_ERROR) errors.push('COUNTING_ERROR');
        if (this.ABNORMAL_DEVICE) errors.push('ABNORMAL_DEVICE');
        if (this.DISCHARGING_FAILURE) errors.push('DISCHARGING_FAILURE');
        return errors;
    }

    getWarnings() {
        const warnings = [];
        if (this.REJECT) warnings.push('REJECT_ACTIVE');
        if (this.REJECT_FULL) warnings.push('REJECT_FULL');
        if (this.STACKER_FULL) warnings.push('STACKER_FULL');
        return warnings;
    }

    billsInHopper() {
        return this.HOPPER;
    }

    canStartCount() {
        if (this.hasErrors()) return { ok: false, reason: `Errores: ${this.getErrorList().join(', ')}` };
        return { ok: true };
    }

    // ─── Session Control ───────────────────────────────────

    setBatchLimit(limit) {
        const val = parseInt(limit, 10);
        this.batchLimit = isNaN(val) || val < 0 ? 0 : Math.min(val, 999);
        console.log(`[STATE] Batch limit set to: ${this.batchLimit === 0 ? 'Sin Límite' : this.batchLimit}`);
    }

    startSession() {
        this.counting = true;
        this.machineReady = true;
        this.batchReached = false;
    }

    stopSession() {
        this.counting = false;
        this.machineReady = false;
        this.countingFinished = false;
        this.escrowAutoOpened = false;
        this.batchReached = false;
    }

    resetCounters() {
        for (const k of DENOMS) {
            this.currentBatch[k] = 0;
            this.sessionTotal[k] = 0;
        }
        this.lastBatchSum = 0;
        this.countingFinished = false;
        this.escrowAutoOpened = false;
        this.batchReached = false;
        this.uiStateText = 'Reseteado';
    }

    // ─── API State Export ──────────────────────────────────

    getApiState(serialConnected) {
        const combinedPiezas = {};
        for (const k of DENOMS) {
            combinedPiezas[k] = this.sessionTotal[k] + this.currentBatch[k];
        }

        const batch = this._getTotals(this.currentBatch);
        const combined = this._getTotals(combinedPiezas);

        return {
            estado: this.uiStateText,
            serialConectado: serialConnected,
            machineReady: this.machineReady,
            counting: this.counting,
            countingFinished: this.countingFinished,
            escrowAutoOpened: this.escrowAutoOpened,
            batchLimit: this.batchLimit,
            batchReached: this.batchReached,
            loteProgreso: this.batchLimit > 0 ? `${batch.piezas} / ${this.batchLimit}` : `${batch.piezas}`,
            machineState: `0x${this.sr1.toString(16)}`,
            machineStateName: this.sr1Name,

            billsDetected: this.billsInHopper() || this.sr1 === 0x41,
            canBeginCount: this.machineReady && !this.counting && !this.hasErrors(),

            loteImporte: batch.importe.toLocaleString('es-AR'),
            lotePiezas: batch.piezas,
            totalImporte: combined.importe.toLocaleString('es-AR'),
            totalPiezasCount: combined.piezas,

            detalles: DENOMS.map(k => ({
                den: k.toString(),
                cant: combinedPiezas[k],
                imp: combinedPiezas[k] * k
            })),

            errors: {
                hasErrors: this.hasErrors(),
                list: this.getErrorList(),
                jam: this.JAMING_ERROR,
                countingError: this.COUNTING_ERROR,
                abnormalDevice: this.ABNORMAL_DEVICE,
                dischargingFailure: this.DISCHARGING_FAILURE,
                rejectFull: this.REJECT_FULL,
                stackerFull: this.STACKER_FULL,
            },

            sensors: {
                hopper: this.HOPPER,
                stacker: this.STACKER,
                reject: this.REJECT,
            },

            frameCount: this.frameCount,
        };
    }

    _getTotals(denomMap) {
        let piezas = 0, importe = 0;
        for (const k of DENOMS) {
            piezas += denomMap[k];
            importe += denomMap[k] * k;
        }
        return { piezas, importe };
    }
}

module.exports = { GFS120StateMachine, DENOMS, MACHINE_STATES };
