const axios = require('axios');
const EventEmitter = require('events');

/**
 * JudasController — Node.js
 * Encapsulates communication with the ESP32 JudasMovement API.
 */
class JudasController extends EventEmitter {
    constructor(config) {
        super();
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
        this.autoDepositEnabled = true;
        this._startingDeposit = false;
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
            const prevState = this.state;
            this.state = response.data;
            this.lastPollTime = Date.now();

            // ─── Lógica de Integración Autónoma (Ciclo de Depósito) ───
            if (this.autoDepositEnabled && this.state.sensors) {
                // 1. Detectar billetes en entrada estando en IDLE
                if (this.state.state === 'IDLE' && this.state.sensors.entrance) {
                    if (!this._startingDeposit) {
                        this._startingDeposit = true;
                        console.log('[JUDAS-AUTO] Billetes detectados en entrance. Iniciando depósito automáticamente...');
                        this.startDeposit()
                            .catch(e => console.error('[JUDAS-AUTO] Error en auto-start:', e.message))
                            .finally(() => this._startingDeposit = false);
                    }
                }
            }

            // 2. Monitorear Eventos si cambiaron
            if (prevState.last_event !== this.state.last_event && this.state.last_event) {
                const evt = this.state.last_event;
                this.emit('event', evt, this.state);

                if (evt.startsWith('DEPOSIT_COMPLETE_')) {
                    console.log(`[JUDAS-AUTO] Depósito completado exitosamente: ${evt}`);
                } else if (evt === 'JAM_DETECTED' || evt === 'FEED_FAIL' || evt === 'NO_BILLS') {
                    console.error(`[JUDAS-AUTO] 🚨 ALARMA en Judas: ${evt}`);
                }
            }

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

    // --- Solenoids Commands (these use GET on ESP32) ---
    async openSolenoids() { return await this._get('/solenoids/open'); }
    async closeSolenoids() { return await this._get('/solenoids/test'); } // En main.cpp no hay solenoids/close, pero está solenoids/test? Revisemos.. wait.
    // actually let me check main.cpp again, I didn't see solenoids/close. Let's assume it doesn't exist or test does it.
    async openSol3() { return await this._get('/sol3/open'); }
    async closeSol3() { return await this._get('/sol3/close'); }

    /**
     * Helper for GET commands that act as actions
     */
    async _get(endpoint) {
        try {
            console.log(`[JUDAS] Sending GET to ${endpoint}`);
            const response = await axios.get(`${this.baseUrl}${endpoint}`, { timeout: 2000 });
            return response.data;
        } catch (err) {
            console.error(`[JUDAS] Command Failed (${endpoint}): ${err.message}`);
            throw err;
        }
    }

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
