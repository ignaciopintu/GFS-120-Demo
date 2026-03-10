const express = require('express');
const app = express();
const port = 80; // ESP32 usually runs on port 80, but we can use any for local testing if we update config

app.use(express.json());

let state = {
    state: "IDLE",
    escrow: "CLOSED",
    last_event: "STARTUP",
    counters: { total: 0, valid: 0 },
    sensors: { entrance: false, z1: false, z2: false, z3: false, z4: false },
    solenoids: { sol1: false, sol2: false, sol3: false }
};

app.get('/api/status', (req, res) => {
    console.log('[MOCK ESP32] GET /api/status');
    res.json(state);
});

app.post('/api/deposit/start', (req, res) => {
    console.log('[MOCK ESP32] POST /api/deposit/start');
    state.state = "DEPOSITING";
    state.last_event = "DEPOSIT_STARTED";
    res.json({ status: "OK" });
});

app.post('/api/deposit/stop', (req, res) => {
    console.log('[MOCK ESP32] POST /api/deposit/stop');
    state.state = "IDLE";
    state.last_event = "USER_STOP";
    res.json({ status: "OK" });
});

app.post('/api/escrow/open', (req, res) => {
    console.log('[MOCK ESP32] POST /api/escrow/open');
    state.escrow = "OPEN";
    state.last_event = "ESCROW_OPENED";
    res.json({ status: "OK" });
});

app.post('/api/escrow/close', (req, res) => {
    console.log('[MOCK ESP32] POST /api/escrow/close');
    state.escrow = "CLOSED";
    state.last_event = "ESCROW_CLOSED";
    res.json({ status: "OK" });
});

app.listen(port, () => {
    console.log(`[MOCK ESP32] Running on http://localhost:${port}`);
});
