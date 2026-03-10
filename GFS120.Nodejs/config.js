const os = require('os');

/**
 * Environment-based configuration for GFS120
 * Automatically detects OS and sets appropriate defaults
 */

// Detect if running on Raspberry Pi (Linux) or Windows PC
const isLinux = os.platform() === 'linux';
const isWindows = os.platform() === 'win32';

// Default serial port based on OS
const defaultPort = isWindows ? 'COM6' : '/dev/ttyUSB1'; // Assuming GFS gets plugged in second
const defaultPrinterPort = isWindows ? 'COM4' : '/dev/ttyUSB0';

// Export configuration with environment variable overrides
module.exports = {
    // Server configuration
    port: parseInt(process.env.SERVER_PORT || '8080'),

    // Serial port configuration
    serialPort: process.env.SERIAL_PORT || defaultPort,
    baudRate: parseInt(process.env.SERIAL_BAUD || '2400'),

    // Simulation mode
    isSimulation: process.env.SIMULATE_GFS120 === 'true',

    // Receipt Printer Configuration
    printer: {
        port: process.env.PRINTER_PORT || defaultPrinterPort,
        baud: parseInt(process.env.PRINTER_BAUD || '19200'),
        cols: parseInt(process.env.PAPER_COLS || '32'),
        dryRun: process.env.DRY_RUN === '1'
    },

    // JudasController ESP32 Configuration
    judas: {
        baseUrl: process.env.JUDAS_API_URL || 'http://192.168.4.1/api',
        pollInterval: 1000 // ms
    },

    // OS detection (for debugging/logging)
    platform: {
        isLinux,
        isWindows,
        name: os.platform()
    }
};
