const os = require('os');

/**
 * Environment-based configuration for GFS120
 * Automatically detects OS and sets appropriate defaults
 */

// Detect if running on Raspberry Pi (Linux) or Windows PC
const isLinux = os.platform() === 'linux';
const isWindows = os.platform() === 'win32';

// Default serial port based on OS
const defaultPort = isWindows ? 'COM6' : '/dev/ttyUSB0';

// Export configuration with environment variable overrides
module.exports = {
    // Server configuration
    port: parseInt(process.env.SERVER_PORT || '8080'),

    // Serial port configuration
    serialPort: process.env.SERIAL_PORT || defaultPort,
    baudRate: parseInt(process.env.SERIAL_BAUD || '2400'),

    // Simulation mode
    isSimulation: process.env.SIMULATE_GFS120 === 'true',

    // OS detection (for debugging/logging)
    platform: {
        isLinux,
        isWindows,
        name: os.platform()
    }
};
