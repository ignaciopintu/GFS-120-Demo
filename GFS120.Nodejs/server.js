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
const { GFS120Protocol, CMD } = require('./gfs120Protocol');
const { GFS120StateMachine } = require('./gfs120StateMachine');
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

        // ─── COUNTING SESSION LOGIC ─────────────────────────────────────
        // When the machine is in an active counting session (machine.counting)
        // and reports 0x52 (batch pause / start request):
        //   - If hopper has bills → auto-continue (send START_COUNT)
        //   - If hopper is empty  → counting finished → auto-open escrow
        // ────────────────────────────────────────────────────────────────
        if (machine.counting && machine.COUNTING_START_REQUEST) {
            if (machine.HOPPER) {
                // Bills still in hopper — auto-continue counting
                console.log('[AUTO] Batch pause (0x52) + hopper has bills → auto-continuing');
                protocol.sendCommand(CMD.START_COUNT);
            } else {
                // Hopper empty — counting finished!
                if (!machine.countingFinished) {
                    machine.countingFinished = true;
                    machine.counting = false;
                    machine.uiStateText = '✅ Conteo finalizado — Retire los billetes';

                    const serialConnected = protocol.getStatus().connected;
                    const finalState = machine.getApiState(serialConnected);
                    console.log(`[COUNT] ✅ Counting finished! Total: ${finalState.totalPiezasCount} billetes, $${finalState.totalImporte}`);

                    // Auto-open escrow so user can retrieve bills
                    console.log('[ESCROW] Auto-opening escrow for bill retrieval...');
                    judas.openEscrow().then(() => {
                        machine.escrowAutoOpened = true;
                        console.log('[ESCROW] ✅ Escrow opened successfully');
                    }).catch(err => {
                        console.error('[ESCROW] ❌ Failed to open escrow:', err.message);
                    });
                }
            }
        }
    });

    protocol.on('connected', () => {
        console.log('[SERVER] Serial connection established');
    });

    protocol.on('disconnected', () => {
        console.log('[SERVER] Serial connection lost — will reconnect');
    });
} else {
    console.log('[SIM] Running in Simulation Mode');
}

// ─── Initialization Sequence ───────────────────────────────
/**
 * Execute the proven init sequence from the C# reference:
 *   1. RESET → wait ACK (with retries)
 *   2. CLEAR_RESULTS → wait ACK
 *   3. MODE_MIX → wait ACK
 * Returns { success: boolean, step?: string }
 */
async function initSequence() {
    console.log('[INIT] ─── Starting initialization sequence ───');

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

    // Step 3: MODE_MIX
    console.log('[INIT] Step 3/3: Sending MODE_MIX...');
    const mixAck = await protocol.sendCommandWithAck(CMD.MODE_MIX, { timeoutMs: 2000, maxRetries: 3 });
    if (!mixAck) {
        return { success: false, step: 'MODE_MIX — no ACK after 3 retries' };
    }

    console.log('[INIT] ─── Initialization complete ✅ ───');
    return { success: true };
}

// ─── API Endpoints ─────────────────────────────────────────

/**
 * POST /api/start — Initialize machine (RESET → CLEAR → MODE_MIX)
 * 
 * This ONLY prepares the machine. It does NOT start counting.
 * The user must then:
 *   1. Place bills in the hopper (UI will show billsDetected = true)
 *   2. Click "Iniciar Conteo" which calls /api/begin-count
 */
app.post('/api/start', async (req, res) => {
    logReq('INIT MACHINE');

    if (isSimulation) return res.json({ status: 'OK', message: 'Simulación' });

    // Check for existing errors
    const check = machine.canStartCount();
    if (!check.ok) {
        console.error(`[INIT] Blocked by errors: ${check.reason}`);
        return res.json({ status: 'ERROR', message: check.reason });
    }

    try {
        const result = await initSequence();

        if (!result.success) {
            console.error(`[INIT] Init failed at: ${result.step}`);
            return res.json({ status: 'ERROR', message: `Init falló en: ${result.step}` });
        }

        machine.resetCounters();
        machine.machineReady = true;  // Machine initialized, but NOT counting yet
        machine.counting = false;     // Explicitly: do NOT auto-start

        // Do NOT send START_COUNT here — wait for user to click "Iniciar Conteo"
        machine.uiStateText = 'Máquina lista — Coloque billetes y presione Iniciar';
        console.log('[INIT] Machine ready. Waiting for user to press BEGIN COUNT.');
        res.json({ status: 'OK', message: 'Máquina inicializada. Coloque billetes y presione Iniciar.' });
    } catch (err) {
        console.error(`[INIT] Exception: ${err.message}`);
        res.json({ status: 'ERROR', message: err.message });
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

    const check = machine.canStartCount();
    if (!check.ok) {
        return res.json({ status: 'ERROR', message: check.reason });
    }

    try {
        machine.counting = true;  // NOW enable session (auto-continue on 0x52 becomes active)

        console.log('[COUNT] User triggered START_COUNT — sending to machine...');
        await protocol.sendCommand(CMD.START_COUNT);

        machine.uiStateText = 'Contando...';
        res.json({ status: 'OK', message: 'Conteo iniciado' });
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
        console.log('[STOP] Sending CANCEL...');
        await protocol.sendCommand(CMD.REMOTE_CANCEL);

        // Wait longer for machine to settle before clearing results
        await sleep(500);

        console.log('[STOP] Sending CLEAR...');
        await protocol.sendCommandWithAck(CMD.CLEAR_RESULTS, { timeoutMs: 2000, maxRetries: 3 });

        // Immediately request status to update UI
        await protocol.sendCommand(CMD.STATUS);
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

/** GET /api/status — Get full machine state */
app.get('/api/status', (req, res) => {
    const serialConnected = isSimulation ? true : protocol.getStatus().connected;
    res.json(machine.getApiState(serialConnected));
});

/** POST /api/close-escrow-and-reset — Close escrow after CONTEO retrieval, save/print ticket, prepare for new count */
app.post('/api/close-escrow-and-reset', async (req, res) => {
    logReq('CLOSE ESCROW & RESET (CONTEO FINISHED)');
    const operatorUser = req.body.user || 'Operador';

    const serialConnected = isSimulation ? true : protocol.getStatus().connected;
    const finalState = machine.getApiState(serialConnected);

    // 1. Process Transaction (Save DB & Print Ticket)
    processTransaction(finalState, operatorUser, 'CONTEO');

    try {
        // 2. Close escrow via Judas ESP32
        console.log('[ESCROW] Closing escrow...');
        await judas.closeEscrow();
        machine.escrowAutoOpened = false;
        console.log('[ESCROW] ✅ Escrow closed');
    } catch (err) {
        console.error('[ESCROW] ❌ Failed to close escrow:', err.message);
    }

    // 3. Reset machine state for a new counting session
    machine.resetCounters();
    machine.stopSession();

    if (!isSimulation) {
        await protocol.sendCommandWithAck(CMD.CLEAR_RESULTS, { timeoutMs: 2000, maxRetries: 2 });
    }

    machine.uiStateText = 'Listo para nuevo conteo';
    res.json({ status: 'OK', message: 'Mecánica reseteada. Ticket impreso.' });
});

/** POST /api/confirm-deposit — Finish deposit cycle, prepare cassette, reset GFS */
app.post('/api/confirm-deposit', async (req, res) => {
    logReq('CONFIRM DEPOSIT');
    const operatorUser = req.body.user || 'Operador';

    const serialConnected = isSimulation ? true : protocol.getStatus().connected;
    const finalState = machine.getApiState(serialConnected);

    // 1. Process Transaction (Save DB & Print Ticket)
    processTransaction(finalState, operatorUser, 'DEPOSITO');

    try {
        // 2. Open Solenoids to drop bills into the cassette
        console.log('[JUDAS] Opening solenoids for deposit...');
        await judas._post('/solenoids/open');
        // Wait 2 secs for mechanics
        await sleep(2000);
        await judas._post('/solenoids/close');
        console.log('[JUDAS] ✅ Solenoids cycled successfully');
    } catch (err) {
        console.error('[JUDAS] ❌ Failed to cycle solenoids:', err.message);
    }

    // 3. Reset machine state for a new counting session
    machine.resetCounters();
    machine.stopSession();

    if (!isSimulation) {
        await protocol.sendCommandWithAck(CMD.CLEAR_RESULTS, { timeoutMs: 2000, maxRetries: 2 });
    }

    machine.uiStateText = 'Listo para nuevo depósito';
    res.json({ status: 'OK', message: 'Depósito confirmado. Ticket impreso.' });
});

/** POST /api/cancel-deposit — Abort deposit, return bills to user without saving */
app.post('/api/cancel-deposit', async (req, res) => {
    logReq('CANCEL DEPOSIT');

    try {
        console.log('[ESCROW] Opening escrow to return bills...');
        await judas.openEscrow();
        machine.escrowAutoOpened = true;
        console.log('[ESCROW] ✅ Escrow opened for return');
    } catch (err) {
        console.error('[ESCROW] ❌ Failed to open escrow:', err.message);
    }

    // Reset machine state
    machine.resetCounters();
    machine.stopSession();

    if (!isSimulation) {
        await protocol.sendCommandWithAck(CMD.CLEAR_RESULTS, { timeoutMs: 2000, maxRetries: 2 });
    }

    machine.uiStateText = 'Operación cancelada';
    res.json({ status: 'OK', message: 'Operación cancelada. Retire los billetes.' });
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

// ─── JudasController (ESP32) ──────────────────────────────
const { JudasController } = require('./judasController');
const judas = new JudasController(config.judas);
judas.startPolling();

// Listen to important hardware events from JudasController
judas.on('event', (evt, state) => {
    console.log(`[SERVER-JUDAS] Hardware Event: ${evt}`);
    if (evt === 'JAM_DETECTED' || evt === 'FEED_FAIL') {
        // Here we could automatically stop the GFS120 if needed
        console.warn(`[SERVER-JUDAS] Critical Judas error, monitoring...`);
    }
});

/**
 * Judas ESP32 Control Endpoints
 */
app.get('/api/judas/status', (req, res) => {
    res.json(judas.getApiState());
});

app.post('/api/judas/deposit/:action', async (req, res) => {
    try {
        const action = req.params.action; // start, stop
        if (action === 'start') await judas.startDeposit();
        else if (action === 'stop') await judas.stopDeposit();
        res.json({ status: 'OK' });
    } catch (err) {
        res.status(500).json({ status: 'ERROR', message: err.message });
    }
});

app.post('/api/judas/escrow/:action', async (req, res) => {
    try {
        const action = req.params.action; // open, close
        if (action === 'open') await judas.openEscrow();
        else if (action === 'close') await judas.closeEscrow();
        res.json({ status: 'OK' });
    } catch (err) {
        res.status(500).json({ status: 'ERROR', message: err.message });
    }
});

app.post('/api/judas/solenoids/:action', async (req, res) => {
    try {
        const action = req.params.action; // open, close
        if (action === 'open') await judas.openSolenoids();
        else if (action === 'close') await judas.closeSolenoids();
        res.json({ status: 'OK' });
    } catch (err) {
        res.status(500).json({ status: 'ERROR', message: err.message });
    }
});

app.post('/api/judas/sol3/:action', async (req, res) => {
    try {
        const action = req.params.action; // open, close
        if (action === 'open') await judas.openSol3();
        else if (action === 'close') await judas.closeSol3();
        res.json({ status: 'OK' });
    } catch (err) {
        res.status(500).json({ status: 'ERROR', message: err.message });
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
