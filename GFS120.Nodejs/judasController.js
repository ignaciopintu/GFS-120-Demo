const axios = require('axios');

/**
 * JudasController — Node.js
 * Encapsulates communication with the ESP32 JudasMovement API.
 */
class JudasController {
    constructor(config) {
        this.baseUrl = config.baseUrl;
        this.pollInterval = config.pollInterval || 1000;
        this.state = {
            state: 'UNKNOWN',
            escrow: 'UNKNOWN',
            last_event: 'NONE',
            counters: { total: 0, valid: 0 },
            sensors: { entrance: false, z1: false, z2: false, z3: false, z4: false },
            solenoids: { sol1: false, sol2: false, sol3: false }
        };
        this.lastPollTime = 0;
        this.isPolling = false;
        this.pollingNode = null;
    }

    /**
     * Start the internal polling loop
     */
    startPolling() {
        if (this.pollingNode) return;
        console.log(`[JUDAS] Starting polling loop at ${this.baseUrl} (${this.pollInterval}ms)`);
        const poll = async () => {
            await this.getStatus();
            this.pollingNode = setTimeout(poll, this.pollInterval);
        };
        poll();
    }

    /**
     * Stop the internal polling loop
     */
    stopPolling() {
        if (this.pollingNode) {
            clearTimeout(this.pollingNode);
            this.pollingNode = null;
        }
    }

    /**
     * GET /api/status — Update internal state
     */
    async getStatus() {
        try {
            this.isPolling = true;
            const response = await axios.get(`${this.baseUrl}/status`, { timeout: 800 });
            this.state = response.data;
            this.lastPollTime = Date.now();
            return this.state;
        } catch (err) {
            console.error(`[JUDAS] Connection Error: ${err.message}`);
            // Keep previous state but mark as disconnected or unknown if needed
            return null;
        } finally {
            this.isPolling = false;
        }
    }

    /**
     * Helper for POST commands
     */
    async _post(endpoint) {
        try {
            console.log(`[JUDAS] Sending POST to ${endpoint}`);
            const response = await axios.post(`${this.baseUrl}${endpoint}`, {}, { timeout: 2000 });
            return response.data;
        } catch (err) {
            console.error(`[JUDAS] Command Failed (${endpoint}): ${err.message}`);
            throw err;
        }
    }

    // --- Deposit Commands ---
    async startDeposit() { return await this._post('/deposit/start'); }
    async stopDeposit() { return await this._post('/deposit/stop'); }

    // --- Escrow Commands ---
    async openEscrow() { return await this._post('/escrow/open'); }
    async closeEscrow() { return await this._post('/escrow/close'); }

    // --- Solenoids Commands ---
    async openSolenoids() { return await this._post('/solenoids/open'); }
    async closeSolenoids() { return await this._post('/solenoids/close'); }
    async openSol3() { return await this._post('/sol3/open'); }
    async closeSol3() { return await this._post('/sol3/close'); }

    /**
     * Returns a snapshot of the current state for API consumption
     */
    getApiState() {
        return {
            ...this.state,
            lastUpdate: this.lastPollTime,
            connected: (Date.now() - this.lastPollTime) < (this.pollInterval * 3)
        };
    }
}

module.exports = { JudasController };
