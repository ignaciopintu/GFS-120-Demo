const ExcelJS = require('exceljs');
const path = require('path');
const fs = require('fs');

const DB_PATH = path.join(__dirname, '..', 'database.xlsx');

/**
 * Ensures the Excel database exists and has the correct headers.
 * If not, creates a new workbook with the appropriate columns.
 */
async function initDB() {
    if (!fs.existsSync(DB_PATH)) {
        console.log('[DB] database.xlsx not found. Creating a new one...');
        const workbook = new ExcelJS.Workbook();
        const sheet = workbook.addWorksheet('Transacciones');

        sheet.columns = [
            { header: 'ID Transaccion', key: 'id', width: 20 },
            { header: 'Fecha y Hora', key: 'date', width: 25 },
            { header: 'Operador', key: 'user', width: 15 },
            { header: 'Tipo Operacion', key: 'type', width: 20 },
            { header: 'Monto Total', key: 'amount', width: 15 },
            { header: 'Saldo Máquina', key: 'balance', width: 15 },
            { header: 'Total Piezas', key: 'totalPieces', width: 12 },
            { header: 'Cant 10', key: 'c10', width: 10 },
            { header: 'Cant 20', key: 'c20', width: 10 },
            { header: 'Cant 50', key: 'c50', width: 10 },
            { header: 'Cant 100', key: 'c100', width: 10 },
            { header: 'Cant 200', key: 'c200', width: 10 },
            { header: 'Cant 500', key: 'c500', width: 10 },
            { header: 'Cant 1000', key: 'c1000', width: 10 },
            { header: 'Cant 2000', key: 'c2000', width: 10 },
            { header: 'Cant 10000', key: 'c10000', width: 10 },
            { header: 'Observaciones', key: 'notes', width: 30 }
        ];

        // Style the header row
        sheet.getRow(1).font = { bold: true };
        sheet.getRow(1).fill = {
            type: 'pattern',
            pattern: 'solid',
            fgColor: { argb: 'FFE0E0E0' }
        };

        await workbook.xlsx.writeFile(DB_PATH);
        console.log('[DB] database.xlsx created successfully.');
    }
}

/**
 * Gets the current machine balance by querying the last transaction's balance.
 */
async function getCurrentBalance() {
    if (!fs.existsSync(DB_PATH)) return 0;

    const workbook = new ExcelJS.Workbook();
    await workbook.xlsx.readFile(DB_PATH);
    const sheet = workbook.getWorksheet('Transacciones');
    
    // Rows are 1-indexed. Row 1 is header.
    const rowCount = sheet.rowCount;
    if (rowCount <= 1) return 0;

    const lastRow = sheet.getRow(rowCount);
    const lastBalance = lastRow.getCell('balance').value;

    return parseFloat(lastBalance) || 0;
}

/**
 * Appends a new transaction to the Excel sheet.
 * 
 * @param {Object} tx Data representing the transaction
 * @param {string} tx.type 'DEPOSITO' | 'COLECTA' | 'CIERRE_TURNO'
 * @param {string} tx.user The operator ID
 * @param {number} tx.amount Total amount to add or subtract depending on type
 * @param {number} tx.totalPieces Total bills/pieces
 * @param {Array<Object>} tx.denominations Desglose de piezas [{den: 100, cant: 5}, ...]
 * @param {string} [tx.notes''] Observaciones opcionales
 */
async function appendTransaction(tx) {
    await initDB();

    const workbook = new ExcelJS.Workbook();
    await workbook.xlsx.readFile(DB_PATH);
    const sheet = workbook.getWorksheet('Transacciones');

    // Calculate new balance
    const currentBalance = await getCurrentBalance();
    let changeAmount = parseFloat(tx.amount) || 0;
    
    // Collections subtract from the balance. Shift closures don't change the hardware balance physically, 
    // unless defined otherwise. Usually CIERRE_TURNO is just a marker.
    if (tx.type === 'COLECTA') {
        changeAmount = -Math.abs(changeAmount);
    } else if (tx.type === 'CIERRE_TURNO') {
        changeAmount = 0; // Balance remains the same
    }

    const newBalance = currentBalance + changeAmount;
    
    // Parse denominations mapping
    const denMap = { c10: 0, c20: 0, c50: 0, c100: 0, c200: 0, c500: 0, c1000: 0, c2000: 0, c10000: 0 };
    if (tx.denominations && Array.isArray(tx.denominations)) {
        tx.denominations.forEach(d => {
            const key = `c${d.den}`;
            if (denMap[key] !== undefined) {
                denMap[key] = d.cant;
            }
        });
    }

    // Prepare row data
    const rowData = {
        id: tx.id || `TX-${Date.now()}`,
        date: new Date().toISOString(),
        user: tx.user || 'Desconocido',
        type: tx.type || 'DEPOSITO',
        amount: parseFloat(tx.amount) || 0,
        balance: newBalance,
        totalPieces: tx.totalPieces || 0,
        ...denMap,
        notes: tx.notes || ''
    };

    const newRow = sheet.addRow(rowData);
    
    // Color code based on transaction type for aesthetics
    if (tx.type === 'CIERRE_TURNO') {
        newRow.fill = { type: 'pattern', pattern: 'solid', fgColor: { argb: 'FFFFF2CC' } }; // Light yellow
    } else if (tx.type === 'COLECTA') {
        newRow.fill = { type: 'pattern', pattern: 'solid', fgColor: { argb: 'FFFCE4D6' } }; // Light orange/red
    } else if (tx.type === 'DEPOSITO') {
        newRow.fill = { type: 'pattern', pattern: 'solid', fgColor: { argb: 'FFE2EFDA' } }; // Light green
    }

    // Commit changes
    await workbook.xlsx.writeFile(DB_PATH);
    console.log(`[DB] Logged transaction ${rowData.id} (${rowData.type}) -> New Balance: $${newBalance}`);

    return { success: true, balance: newBalance, data: rowData };
}

/**
 * Retrieves the transaction history, sorted from newest to oldest.
 * @param {number} limit Max number of rows to return
 */
async function getHistory(limit = 100) {
    if (!fs.existsSync(DB_PATH)) return [];

    const workbook = new ExcelJS.Workbook();
    await workbook.xlsx.readFile(DB_PATH);
    const sheet = workbook.getWorksheet('Transacciones');
    
    const rows = [];
    const rowCount = sheet.rowCount;
    if (rowCount <= 1) return [];

    const startRow = Math.max(2, rowCount - limit + 1);
    
    for (let i = rowCount; i >= startRow; i--) {
        const row = sheet.getRow(i);
        const values = row.values;
        if (!values || !values.length) continue;
        
        // ExcelJS row.values is 1-indexed sparse array
        rows.push({
            id: values[1],
            date: values[2],
            user: values[3],
            type: values[4],
            amount: values[5],
            balance: values[6],
            totalPieces: values[7],
            c10: values[8],
            c20: values[9],
            c50: values[10],
            c100: values[11],
            c200: values[12],
            c500: values[13],
            c1000: values[14],
            c2000: values[15],
            c10000: values[16],
            notes: values[17]
        });
    }

    return rows;
}

/**
 * Calculates current inventory totals for each denomination 
 * by summing all deposits and subtracting collections.
 */
async function getInventory() {
    if (!fs.existsSync(DB_PATH)) return { balance: 0, denominations: {} };

    const workbook = new ExcelJS.Workbook();
    await workbook.xlsx.readFile(DB_PATH);
    const sheet = workbook.getWorksheet('Transacciones');
    
    let balance = 0;
    const inventory = { c10: 0, c20: 0, c50: 0, c100: 0, c200: 0, c500: 0, c1000: 0, c2000: 0, c10000: 0 };
    
    const rowCount = sheet.rowCount;
    if (rowCount > 1) {
        // Just read the last balance for the total
        const lastRow = sheet.getRow(rowCount);
        balance = parseFloat(lastRow.getCell('balance').value) || 0;
        
        // Sum denominations (assuming only deposits add pieces, collections subtract from global, 
        // but since we only have global amount for collections, calculating strict piece inventory 
        // after collection is tricky unless collection specifies pieces. Assuming collections empty all.)
        
        // Precise approach: go row by row since last collection/empty
        let startComputingRow = 2; // Default to beginning
        for (let i = rowCount; i >= 2; i--) {
            const rowType = sheet.getRow(i).getCell('type').value;
            // Assuming COLECTA clears the machine vault physically
            if (rowType === 'COLECTA') {
                startComputingRow = i + 1;
                break;
            }
        }
        
        for (let i = startComputingRow; i <= rowCount; i++) {
            const row = sheet.getRow(i);
            const rowType = row.getCell('type').value;
            
            if (rowType === 'DEPOSITO') {
                inventory.c10 += parseInt(row.getCell('c10').value) || 0;
                inventory.c20 += parseInt(row.getCell('c20').value) || 0;
                inventory.c50 += parseInt(row.getCell('c50').value) || 0;
                inventory.c100 += parseInt(row.getCell('c100').value) || 0;
                inventory.c200 += parseInt(row.getCell('c200').value) || 0;
                inventory.c500 += parseInt(row.getCell('c500').value) || 0;
                inventory.c1000 += parseInt(row.getCell('c1000').value) || 0;
                inventory.c2000 += parseInt(row.getCell('c2000').value) || 0;
                inventory.c10000 += parseInt(row.getCell('c10000').value) || 0;
            }
        }
    }

    return {
        balance,
        denominations: inventory
    };
}

// Prepare DB folder and initially create file on boot
initDB().catch(console.error);

module.exports = {
    initDB,
    getCurrentBalance,
    appendTransaction,
    getHistory,
    getInventory
};
