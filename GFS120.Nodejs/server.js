/**
 * GFS-120 Server — Node.js
 * Thin HTTP API layer over the protocol engine and state machine.
 * 
 * Architecture:
 *   gfs120Protocol.js   → Serial I/O, framing, ACK/NAK, retries
 *   gfs120StateMachine.js → State parsing, error flags, denom counts
 *   server.js (this)     → Express API endpoints + glue logic
 */
const express = require('express');
const cors = require('cors');
const path = require('path');
const config = require('./config');
const { GFS120Protocol, CMD, buildBatchCommand } = require('./gfs120Protocol');
const { GFS120StateMachine, DENOMS } = require('./gfs120StateMachine');
const { printTicket, printDepositTicket, setPrinterConfig } = require('./printer');
const db = require('./utils/db');

// Initialize Printer Settings
setPrinterConfig(config.printer);


// ─── Setup ─────────────────────────────────────────────────
const app = express();
const port = config.port;
const isSimulation = config.isSimulation;

const protocol = new GFS120Protocol();
const machine = new GFS120StateMachine();

app.use(cors());
app.use(express.static(path.join(__dirname, 'public')));
app.use(express.json());

// ─── Serial Init ───────────────────────────────────────────
if (!isSimulation) {
    protocol.init({
        portName: config.serialPort,
        baudRate: config.baudRate,
    });

    // Wire protocol events to state machine
    protocol.on('frame', (frame) => {
        machine.handleFrame(frame);

        // ─── REAL-TIME BATCH LIMIT STOP ────────────────────────────────
        // If batch limit is set and the batch reaches or exceeds the limit,
        // stop the machine immediately via REMOTE_CANCEL so it stops feeding!
        if (machine.batchLimit > 0 && (machine.batchReached || machine.lastBatchSum >= machine.batchLimit)) {
            if (machine.counting || machine.COUNTING || machine.sr1 === 0x49 || machine.sr1 === 0x51 || machine.sr1 === 0x61) {
                console.log(`[BATCH] 🛑 Batch limit reached (${machine.lastBatchSum}/${machine.batchLimit} bills)! Sending REMOTE_CANCEL to halt machine...`);
                machine.counting = false;
                machine.batchReached = true;
                machine.uiStateText = `⏸️ Lote alcanzado (${machine.lastBatchSum} u.) — Retire los billetes para continuar`;
                protocol.sendCommand(CMD.REMOTE_CANCEL);
                return;
            }
        }

        // ─── COUNTING SESSION LOGIC ─────────────────────────────────────
        // When the machine reports 0x52 (batch pause / start request):
        //   - If batch reached → pause for operator (do NOT auto-continue)
        //   - If hopper has bills and batch not reached → auto-continue (send START_COUNT)
        //   - If hopper is empty and bills were counted → counting finished → auto-open escrow
        // ────────────────────────────────────────────────────────────────
        if (machine.COUNTING_START_REQUEST) {
            // Check if batch limit is reached — MUST pause for operator
            if (machine.batchLimit > 0 && (machine.batchReached || machine.lastBatchSum >= machine.batchLimit)) {
                machine.counting = false;
                machine.batchReached = true;
                machine.uiStateText = `⏸️ Lote alcanzado (${machine.lastBatchSum} u.) — Retire los billetes para continuar`;
                console.log(`[BATCH] Batch pause (${machine.sr1Name}) + batchReached=true (${machine.lastBatchSum}/${machine.batchLimit}). Waiting for operator.`);
                return;
            }

            if (machine.HOPPER || machine.sr1 === 0x4A || machine.sr1 === 0x52 || machine.sr1 === 0x62) {
                if (machine.machineReady || machine.counting) {
                    // Bills in hopper and machine ready -> send batch command to start count!
                    console.log(`[AUTO-BATCH] Bills detected in hopper (${machine.sr1Name}) -> Transmitting batch command (${machine.batchLimit || 'Sin límite'} u., mode=${currentMachineMode})...`);
                    machine.counting = true;
                    const startCmd = buildBatchCommand(machine.batchLimit, currentMachineMode);
                    protocol.sendCommand(startCmd);
                }
            } else if (machine.lastBatchSum > 0) {
                    // Hopper empty after counting bills — counting finished!
                    if (!machine.countingFinished) {
                        machine.countingFinished = true;
                        machine.counting = false;
                        machine.uiStateText = '✅ Conteo finalizado — Retire los billetes';

                        const serialConnected = protocol.getStatus().connected;
                        const finalState = machine.getApiState(serialConnected);
                        console.log(`[COUNT] ✅ Counting finished! Total: ${finalState.totalPiezasCount} billetes, $${finalState.totalImporte}`);
                    }
            } else {
                machine.uiStateText = 'Coloque billetes en la tolva para iniciar...';
            }
        }
    });

    // ─── Continuous Serial Status Polling (250ms) ───────────────
    let serialPollInterval = null;
    function startSerialPolling() {
        if (serialPollInterval) return;
        serialPollInterval = setInterval(async () => {
            if (!protocol.isConnected) return;
            if (protocol._waitingForAck) return;

            try {
                await protocol.sendCommand(CMD.STATUS);
            } catch (e) {
                // Ignore polling errors
            }
        }, 250);
    }

    function stopSerialPolling() {
        if (serialPollInterval) {
            clearInterval(serialPollInterval);
            serialPollInterval = null;
        }
    }

    protocol.on('connected', () => {
        console.log('[SERVER] Serial connection established — starting STATUS polling (250ms)');
        startSerialPolling();
    });

    protocol.on('disconnected', () => {
        console.log('[SERVER] Serial connection lost — stopping STATUS polling');
        stopSerialPolling();
    });

    protocol.on('error', (err) => {
        console.error('[SERVER] ⚠️ Serial protocol error:', err.message);
    });
} else {
    console.log('[SIM] Running in Simulation Mode');
}

process.on('uncaughtException', (err) => {
    console.error('[SERVER] ⚠️ Uncaught Exception:', err.message);
});

// ─── Initialization Sequence ───────────────────────────────
let currentMachineMode = 'DD'; // 'DD' (Different Denomination), 'CNT' (Conteo simple), 'MIX' (Valuación)

/**
 * Execute the proven init sequence from the C# reference:
 *   1. RESET → wait ACK (with retries)
 *   2. CLEAR_RESULTS → wait ACK
 *   3. MODE_DD / MODE_CNT / MODE_MIX → wait ACK
 * Returns { success: boolean, step?: string }
 */
async function initSequence(mode = currentMachineMode) {
    stopSerialPolling();
    try {
        currentMachineMode = mode;
        console.log(`[INIT] ─── Starting initialization sequence (${mode} Mode) ───`);

        // Step 1: RESET
        console.log('[INIT] Step 1/3: Sending RESET...');
        const resetAck = await protocol.sendCommandWithAck(CMD.RESET, { timeoutMs: 2000, maxRetries: 3 });
        if (!resetAck) {
            return { success: false, step: 'RESET — no ACK after 3 retries' };
        }
        await sleep(100);

        // Step 2: CLEAR RESULTS
        console.log('[INIT] Step 2/3: Sending CLEAR_RESULTS...');
        const clearAck = await protocol.sendCommandWithAck(CMD.CLEAR_RESULTS, { timeoutMs: 2000, maxRetries: 3 });
        if (!clearAck) {
            console.warn('[INIT] CLEAR_RESULTS no ACK — continuing anyway (non-critical)');
        }
        await sleep(50);

        // Step 3: MODE_DD, MODE_CNT or MODE_MIX
        let modeCmd = CMD.MODE_DD;
        let modeName = 'MODE_DD';
        if (mode === 'CNT') {
            modeCmd = CMD.MODE_CNT;
            modeName = 'MODE_CNT';
        } else if (mode === 'MIX') {
            modeCmd = CMD.MODE_MIX;
            modeName = 'MODE_MIX';
        }

        console.log(`[INIT] Step 3/3: Sending ${modeName}...`);
        const modeAck = await protocol.sendCommandWithAck(modeCmd, { timeoutMs: 2000, maxRetries: 3 });
        if (!modeAck) {
            return { success: false, step: `${modeName} — no ACK after 3 retries` };
        }

        console.log(`[INIT] ─── Initialization complete ✅ (${mode} Mode active) ───`);

        // Send hardware batch configuration if set
        if (machine.batchLimit > 0) {
            const batchCmd = buildBatchCommand(machine.batchLimit, mode);
            console.log(`[INIT] Transmitting hardware batch limit (${machine.batchLimit} u.) in ${mode} mode...`);
            await protocol.sendCommandWithAck(batchCmd, { timeoutMs: 1500, maxRetries: 2 });
        }

        return { success: true };
    } finally {
        startSerialPolling();
    }
}

// ─── API Endpoints ─────────────────────────────────────────

/**
 * POST /api/start — Initialize machine (RESET → CLEAR → MODE_CNT / MODE_MIX)
 */
app.post('/api/start', async (req, res) => {
    logReq('INIT MACHINE');

    if (isSimulation) return res.json({ status: 'OK', message: 'Simulación' });

    const mode = (req.body && req.body.mode) ? req.body.mode : currentMachineMode;

    // Check for existing errors
    const check = machine.canStartCount();
    if (!check.ok) {
        console.error(`[INIT] Blocked by errors: ${check.reason}`);
        return res.json({ status: 'ERROR', message: check.reason });
    }

    try {
        const result = await initSequence(mode);

        if (!result.success) {
            console.error(`[INIT] Init failed at: ${result.step}`);
            return res.json({ status: 'ERROR', message: `Init falló en: ${result.step}` });
        }

        machine.resetCounters();
        machine.machineReady = true;  // Machine initialized, but NOT counting yet
        machine.counting = false;     // Explicitly: do NOT auto-start

        // Do NOT send START_COUNT here — wait for user to click "Iniciar Conteo"
        machine.uiStateText = 'Máquina lista — Coloque billetes y presione Iniciar';
        console.log(`[INIT] Machine ready in ${currentMachineMode} mode. Waiting for user to press BEGIN COUNT.`);
        res.json({ status: 'OK', message: `Máquina inicializada en modo ${currentMachineMode}. Coloque billetes y presione Iniciar.` });
    } catch (err) {
        console.error(`[INIT] Exception: ${err.message}`);
        res.json({ status: 'ERROR', message: err.message });
    }
});

/** GET /api/mode — Get current machine mode */
app.get('/api/mode', (req, res) => {
    res.json({ status: 'OK', mode: currentMachineMode });
});

/** POST /api/mode — Switch between DD, CNT and MIX mode */
app.post('/api/mode', async (req, res) => {
    let targetMode = 'DD';
    if (req.body.mode === 'MIX') targetMode = 'MIX';
    else if (req.body.mode === 'CNT') targetMode = 'CNT';
    else targetMode = 'DD';
    logReq(`SET MODE (${targetMode})`);
    try {
        const result = await initSequence(targetMode);
        if (result.success) {
            res.json({ status: 'OK', mode: targetMode, message: `Modo ${targetMode} configurado` });
        } else {
            res.json({ status: 'ERROR', message: `Fallo al cambiar a ${targetMode}: ${result.step}` });
        }
    } catch (e) {
        res.json({ status: 'ERROR', message: e.message });
    }
});

/**
 * POST /api/begin-count — User explicitly starts counting
 * 
 * This is the ONLY way counting begins. The machine must be initialized
 * first via /api/start. Ideally, bills should be in the hopper.
 */
app.post('/api/begin-count', async (req, res) => {
    logReq('BEGIN COUNT (manual trigger)');

    if (isSimulation) return res.json({ status: 'OK', message: 'Simulación' });

    if (!machine.machineReady) {
        return res.json({ status: 'ERROR', message: 'Máquina no inicializada. Llame /api/start primero.' });
    }

    if (req.body && req.body.batchLimit !== undefined) {
        machine.setBatchLimit(parseInt(req.body.batchLimit, 10));
    }

    const check = machine.canStartCount();
    if (!check.ok) {
        return res.json({ status: 'ERROR', message: check.reason });
    }

    try {
        machine.counting = true;  // NOW enable session (auto-continue on 0x52 becomes active)
        machine.batchReached = false;

        console.log(`[COUNT] User triggered START_COUNT (batchLimit=${machine.batchLimit}, mode=${currentMachineMode}) — sending to machine...`);
        const startCmd = buildBatchCommand(machine.batchLimit, currentMachineMode);
        await protocol.sendCommand(startCmd);

        machine.uiStateText = 'Contando...';
        res.json({ status: 'OK', message: 'Conteo iniciado', batchLimit: machine.batchLimit });
    } catch (err) {
        console.error(`[COUNT] Exception: ${err.message}`);
        res.json({ status: 'ERROR', message: err.message });
    }
});

// ─── Transaction Helper ──────────────────────────────────────
/**
 * Processes a completed transaction: saves to DB and prints the ticket.
 */
async function processTransaction(finalState, operatorUser, transactionType) {
    try {
        const amountStr = String(finalState.totalImporte).replace(/\./g, '').replace(/,/g, '.');
        const amount = parseFloat(amountStr) || 0;

        if (amount > 0) {
            console.log(`[TICKET] Processing ${transactionType} transaction for $${amount}...`);
            
            // 1. Save to Excel DB
            try {
                const denominations = finalState.detalles.map(d => ({ den: parseInt(d.den), cant: d.cant })).filter(d => d.cant > 0);
                await db.appendTransaction({
                    type: transactionType,
                    user: operatorUser,
                    amount: amount,
                    totalPieces: finalState.totalPiezasCount,
                    denominations: denominations,
                    notes: `Operación GFS-120: ${transactionType}`
                });
            } catch (dbErr) {
                console.error('[DB] Failed to save transaction to Excel:', dbErr.message);
            }

            // 2. Print Ticket
            const payload = {
                amount: amount,
                currency: "$",
                transaction_id: `${transactionType.substring(0,3)}-${Date.now()}`,
                machine_id: "GFS-120",
                user: operatorUser,
                timestamp: new Date().toISOString()
            };

            printDepositTicket(payload).then(() => {
                console.log(`[TICKET] ${transactionType} ticket printed successfully.`);
            }).catch(err => {
                console.error(`[TICKET] Failed to print ${transactionType} ticket:`, err.message);
            });
        } else {
            console.log('[TICKET] Skipping ticket printing (Amount is 0).');
        }
    } catch (err) {
        console.error('[TICKET] Error formulating ticket logic:', err.message);
    }
}

/** POST /api/stop — End counting session */
app.post('/api/stop', async (req, res) => {
    logReq('STOP SESSION');
    const operatorUser = req.body.user || 'Operador';

    // 1. Get the final state before clearing the machine
    const serialConnected = isSimulation ? true : protocol.getStatus().connected;
    const finalState = machine.getApiState(serialConnected);

    // Stop the session in the machine object
    machine.stopSession();

    if (!isSimulation) {
        console.log('[STOP] Finalizing session: Sending hardware RESET + CLEAR to Glory...');
        stopSerialPolling();
        try {
            await protocol.sendCommand(CMD.REMOTE_CANCEL);
            await sleep(300);
            await protocol.sendCommandWithAck(CMD.RESET, { timeoutMs: 2000, maxRetries: 2 });
            await sleep(100);
            await protocol.sendCommandWithAck(CMD.CLEAR_RESULTS, { timeoutMs: 2000, maxRetries: 2 });
        } catch (e) {
            console.error('[STOP] Error during final reset:', e.message);
        } finally {
            startSerialPolling();
        }
    }

    console.log('[STOP] Session ended. Machine cleared, software counters retained.');

    // 2. Automatically print the deposit ticket
    processTransaction(finalState, operatorUser, 'EMERGENCIA');

    // 3. Respond to the frontend
    res.json({ status: 'OK', message: 'Conteo finalizado' });
});

/** POST /api/collection — Withdraw money */
app.post('/api/collection', async (req, res) => {
    logReq('COLLECTION');
    const operatorUser = req.body.user || 'Operador';
    const amount = parseFloat(req.body.amount) || 0;
    
    try {
        const result = await db.appendTransaction({
            type: 'COLECTA',
            user: operatorUser,
            amount: amount,
            notes: req.body.notes || 'Retiro de caudales'
        });
        res.json({ status: 'OK', message: 'Colecta registrada', balance: result.balance });
    } catch (e) {
        res.json({ status: 'ERROR', message: e.message });
    }
});

/** POST /api/shift-close — End of shift */
app.post('/api/shift-close', async (req, res) => {
    logReq('SHIFT CLOSE');
    const operatorUser = req.body.user || 'Operador';
    
    try {
        const currentBalance = await db.getCurrentBalance();
        const result = await db.appendTransaction({
            type: 'CIERRE_TURNO',
            user: operatorUser,
            amount: currentBalance,  // Informational only, doesn't add/subtract
            notes: req.body.notes || 'Cierre de turno'
        });
        res.json({ status: 'OK', message: 'Cierre de turno registrado', balance: result.balance });
    } catch (e) {
        res.json({ status: 'ERROR', message: e.message });
    }
});

/** GET /api/history — Get transaction history */
app.get('/api/history', async (req, res) => {
    try {
        const limit = parseInt(req.query.limit) || 100;
        const history = await db.getHistory(limit);
        res.json(history);
    } catch (e) {
        res.json({ status: 'ERROR', message: e.message });
    }
});

/** GET /api/inventory — Get current physical pieces and balance */
app.get('/api/inventory', async (req, res) => {
    try {
        const inventory = await db.getInventory();
        res.json(inventory);
    } catch (e) {
        res.json({ status: 'ERROR', message: e.message });
    }
});

/** POST /api/reset — Full machine reset */
app.post('/api/reset', async (req, res) => {
    logReq('REMOTE RESET');
    machine.resetCounters();
    machine.stopSession();

    if (isSimulation) return res.json({ status: 'OK', message: 'Simulación' });

    try {
        const resetAck = await protocol.sendCommandWithAck(CMD.RESET, { timeoutMs: 2000, maxRetries: 3 });
        await sleep(100);
        const clearAck = await protocol.sendCommandWithAck(CMD.CLEAR_RESULTS, { timeoutMs: 2000, maxRetries: 2 });

        const acked = resetAck && clearAck;
        res.json({ status: acked ? 'OK' : 'TIMEOUT', message: 'Máquina reseteada' });
    } catch (err) {
        res.json({ status: 'ERROR', message: err.message });
    }
});

/** POST /api/clear — Clear machine counters */
app.post('/api/clear', async (req, res) => {
    logReq('CLEAR MACHINE');

    if (isSimulation) return res.json({ status: 'OK', message: 'Simulación' });

    try {
        const ack = await protocol.sendCommandWithAck(CMD.CLEAR_RESULTS, { timeoutMs: 1000, maxRetries: 2 });
        res.json({ status: ack ? 'OK' : 'TIMEOUT', message: 'Contadores borrados' });
    } catch (err) {
        res.json({ status: 'ERROR', message: err.message });
    }
});

/** GET /api/batch — Get current batch limit and status */
app.get('/api/batch', (req, res) => {
    res.json({
        status: 'OK',
        batchLimit: machine.batchLimit,
        batchReached: machine.batchReached
    });
});

/** POST /api/batch — Configure batch limit (0 = no limit / max 200) */
app.post('/api/batch', async (req, res) => {
    logReq('SET BATCH LIMIT');
    const limit = parseInt(req.body.batchLimit, 10);
    if (isNaN(limit) || limit < 0 || limit > 999) {
        return res.status(400).json({ status: 'ERROR', message: 'batchLimit debe ser un entero entre 0 y 999' });
    }
    machine.setBatchLimit(limit);

    if (!isSimulation && protocol.getStatus().connected && !machine.counting) {
        try {
            const cmd = buildBatchCommand(limit, currentMachineMode);
            console.log(`[BATCH] Transmitting hardware batch limit (${limit || 'Sin límite'}) to Glory in ${currentMachineMode} mode...`);
            stopSerialPolling();
            try {
                await protocol.sendCommandWithAck(cmd, { timeoutMs: 1500, maxRetries: 2 });
            } finally {
                startSerialPolling();
            }
        } catch (e) {
            console.warn(`[BATCH] Hardware batch transmit note: ${e.message}`);
        }
    }

    res.json({
        status: 'OK',
        message: limit === 0 ? 'Lote configurado: Sin límite' : `Lote configurado: ${limit} billetes`,
        batchLimit: machine.batchLimit
    });
});

/** POST /api/continue-batch — Resume counting for next batch */
app.post('/api/continue-batch', async (req, res) => {
    logReq('CONTINUE BATCH');

    // Accumulate the batch into session totals
    for (const k of DENOMS) {
        machine.sessionTotal[k] += machine.currentBatch[k];
        machine.currentBatch[k] = 0;
    }
    machine.lastBatchSum = 0;
    machine.batchReached = false;
    machine.counting = true;
    machine.uiStateText = 'Contando...';

    if (isSimulation) {
        return res.json({ status: 'OK', message: 'Simulación: Lote reanudado' });
    }

    try {
        const startCmd = buildBatchCommand(machine.batchLimit, currentMachineMode);
        console.log(`[BATCH] Continuing batch — sending command to machine...`);
        await protocol.sendCommand(startCmd);
        res.json({ status: 'OK', message: 'Siguiente lote iniciado' });
    } catch (err) {
        console.error(`[BATCH] Exception: ${err.message}`);
        res.json({ status: 'ERROR', message: err.message });
    }
});

/** GET /api/status — Get full machine state */
app.get('/api/status', (req, res) => {
    const serialConnected = isSimulation ? true : protocol.getStatus().connected;
    const state = machine.getApiState(serialConnected);
    state.currentMode = currentMachineMode;
    res.json(state);
});

/** POST /api/finalize-count (and alias /api/close-escrow-and-reset) — Finalize count, save DB, print ticket, reset Glory */
app.post(['/api/finalize-count', '/api/close-escrow-and-reset'], async (req, res) => {
    logReq('FINALIZE COUNT (RESET)');
    const operatorUser = req.body.user || 'Operador';

    const serialConnected = isSimulation ? true : protocol.getStatus().connected;
    const finalState = machine.getApiState(serialConnected);

    // 1. Process Transaction (Save DB & Print Ticket)
    processTransaction(finalState, operatorUser, 'CONTEO');

    // 2. Reset machine state and send hardware RESET + CLEAR for new counting session
    machine.resetCounters();
    machine.stopSession();

    if (!isSimulation) {
        console.log('[RESET] Finalizing count: Sending hardware RESET + CLEAR to Glory...');
        stopSerialPolling();
        try {
            await protocol.sendCommandWithAck(CMD.RESET, { timeoutMs: 2000, maxRetries: 2 });
            await sleep(100);
            await protocol.sendCommandWithAck(CMD.CLEAR_RESULTS, { timeoutMs: 2000, maxRetries: 2 });
        } catch (e) {
            console.error('[RESET] Error during final reset:', e.message);
        } finally {
            startSerialPolling();
        }
    }

    machine.uiStateText = 'Listo para nuevo conteo';
    res.json({ status: 'OK', message: 'Conteo finalizado y máquina reseteada.' });
});

/** GET /api/debug-packet — Raw debug info */
app.get('/api/debug-packet', (req, res) => {
    res.json({
        frameCount: machine.frameCount,
        serialStatus: protocol.getStatus(),
        machineState: `0x${machine.sr1.toString(16)}`,
        stateName: machine.sr1Name,
        errors: machine.getErrorList(),
        sensors: {
            hopper: machine.HOPPER,
            stacker: machine.STACKER,
            reject: machine.REJECT,
        },
    });
});

/** 
 * POST /ticket — Imprime ticket genérico (legacy compatibility with python server) 
 */
app.post('/ticket', async (req, res) => {
    try {
        const data = req.body;
        await printTicket(data);
        res.json({ status: "ok" });
    } catch (err) {
        res.status(400).json({ status: "error", detail: err.message });
    }
});

/** 
 * POST /deposit — Imprime comprobante de depósito (legacy compatibility with python server) 
 */
app.post('/deposit', async (req, res) => {
    try {
        const data = req.body;
        await printDepositTicket(data);
        res.json({ status: "ok" });
    } catch (err) {
        res.status(400).json({ status: "error", detail: err.message });
    }
});




// ─── Helpers ───────────────────────────────────────────────
function logReq(name) {
    console.log(`[API] ${new Date().toLocaleTimeString()}: ${name}`);
}

function sleep(ms) {
    return new Promise(resolve => setTimeout(resolve, ms));
}

// ─── Server Start ──────────────────────────────────────────
app.listen(port, () => {
    console.log(`\n╔══════════════════════════════════════════╗`);
    console.log(`║  GFS-120 Server — http://localhost:${port}  ║`);
    console.log(`╠══════════════════════════════════════════╣`);
    console.log(`║  Serial: ${config.serialPort.padEnd(10)} @ ${config.baudRate} baud (7E1)  ║`);
    console.log(`║  Simulation: ${String(isSimulation).padEnd(28)}║`);
    console.log(`║  Polling: 300ms                          ║`);
    console.log(`╚══════════════════════════════════════════╝\n`);
});
