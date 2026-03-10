const { SerialPort } = require('serialport');

async function listPorts() {
    console.log("=== PUERTOS COM DETECTADOS ===");
    const ports = await SerialPort.list();
    if (ports.length === 0) {
        console.log("No se detectó ningún puerto COM conectado.");
    } else {
        ports.forEach((port) => {
            console.log(`- ${port.path} (Fabricante: ${port.manufacturer || 'Desconocido'})`);
        });
    }
}

listPorts();
