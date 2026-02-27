const { printDepositTicket, setPrinterConfig } = require('./printer');

async function run() {
    setPrinterConfig({ dry: true, cols: 32 });

    const payload = {
        amount: 12500.50,
        currency: "$",
        transaction_id: "TEST-1234",
        machine_id: "GFS-120",
        user: "Operador 1",
        timestamp: new Date("2023-10-27T10:00:00Z").toISOString()
    };

    console.log("Testing printDepositTicket(DRY_RUN)...");
    await printDepositTicket(payload);
    console.log("Done!");
}

run();
