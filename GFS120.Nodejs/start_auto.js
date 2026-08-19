const { SerialPort } = require('serialport');
const { spawn } = require('child_process');
const os = require('os');

/**
 * Auto-detect USB Serial Ports for GFS-120 and Thermal Printer
 * 
 * Logic:
 *  - The USB-Serial TTL adapter (Printer) is usually made by FTDI, Prolific, or CH340.
 *    We know it showed up as "FTDI" in the test on Windows.
 *  - The GFS-120 has its own USB-to-Serial converter internally. 
 *    If we find FTDI, we assign it to PRINTER_PORT.
 *    The remaining valid COM/ttyUSB port is assigned to SERIAL_PORT.
 */

async function startServer() {
    console.log("==================================================");
    console.log("  Iniciando Auto-Detección de Puertos USB...      ");
    console.log("==================================================");

    try {
        const ports = await SerialPort.list();
        let printerPort = null;
        let controlPort = null;

        if (ports.length === 0) {
            console.log("❌ CRÍTICO: No se detectaron puertos seriales conectados.");
            console.log("Asegurate de que los cables USB estén enchufados.");
            // We will still start the server, just in simulation mode if configured
        } else {
            console.log(`Buscando dispositivos entre ${ports.length} puertos detectados...`);

            // Log what we found for debugging
            ports.forEach(port => {
                const isUSB = port.path.includes('USB') || port.path.includes('COM');
                if (isUSB) {
                    console.log(` - Detectado: ${port.path} (Fabricante: ${port.manufacturer || 'Desconocido'})`);
                }
            });

            // 1. Find Printer (FTDI based on our earlier test)
            const ftdiPort = ports.find(p => (p.manufacturer && p.manufacturer.toUpperCase().includes('FTDI')));

            if (ftdiPort) {
                printerPort = ftdiPort.path;
                console.log(`✅ [IMPRESORA] Asignada automáticamente a: ${printerPort} (chip FTDI)`);
            } else {
                // If no exact FTDI, but only 1 port, assume it's whatever is left if configured
                console.log(`⚠️ [IMPRESORA] No se encontró un chip FTDI exactamente.`);
            }

            // 2. Find GFS-120 (Prolific, true USB adapter, avoiding virtual Bluetooth COM ports)
            const gfsPort = ports.find(p => p.path !== printerPort && (
                (p.manufacturer && (p.manufacturer.includes('Prolific') || p.manufacturer.includes('Silicon') || p.manufacturer.includes('FTDI') || p.manufacturer.includes('CH340'))) ||
                (p.pnpId && p.pnpId.includes('USB')) ||
                (p.vendorId !== undefined)
            ));

            if (gfsPort) {
                controlPort = gfsPort.path;
                console.log(`✅ [GFS-120] Asignada automáticamente a: ${controlPort} (${gfsPort.friendlyName || gfsPort.manufacturer || 'USB Serial'})`);
            } else {
                const otherPorts = ports.filter(p => p.path !== printerPort && (!p.pnpId || !p.pnpId.includes('BTHENUM')));
                if (otherPorts.length > 0) {
                    controlPort = otherPorts[0].path;
                    console.log(`✅ [GFS-120] Asignada a: ${controlPort}`);
                } else {
                    console.log(`⚠️ [GFS-120] No se encontró el equipo Glory conectado. Usando COM7 por defecto.`);
                    controlPort = 'COM7';
                }
            }
        }

        // Prepare Environment Variables
        const env = Object.assign({}, process.env);

        // If we found the ports, override config.js defaults
        if (printerPort) env.PRINTER_PORT = printerPort;
        if (controlPort) env.SERIAL_PORT = controlPort;

        // Default printer baud
        if (!env.PRINTER_BAUD) env.PRINTER_BAUD = "19200";

        console.log("--------------------------------------------------");
        console.log("Levantando servidor Node.js...");
        console.log("--------------------------------------------------\n");

        // Start server.js with the injected environment variables
        const serverProcess = spawn('node', ['server.js'], {
            env: env,
            stdio: 'inherit', // Pass stdout/stderr directly to the terminal
            shell: os.platform() === 'win32'
        });

        serverProcess.on('error', (err) => {
            console.error('Failed to start server process.', err);
        });

    } catch (err) {
        console.error("Error durante la autodetección:", err);
    }
}

startServer();
