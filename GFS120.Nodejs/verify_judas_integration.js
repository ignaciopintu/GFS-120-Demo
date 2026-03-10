const axios = require('axios');

const BASE_URL = 'http://localhost:8080/api/judas';

async function test() {
    console.log('--- JudasController Verification ---');

    try {
        // 1. Check status
        console.log('\n[TEST] Getting Status...');
        const status = await axios.get(`${BASE_URL}/status`);
        console.log('Status Response:', status.data);

        // 2. Start deposit
        console.log('\n[TEST] Starting Deposit...');
        const start = await axios.post(`${BASE_URL}/deposit/start`);
        console.log('Start Response:', start.data);

        // 3. Check status again
        setTimeout(async () => {
            console.log('\n[TEST] Checking status after start...');
            const status2 = await axios.get(`${BASE_URL}/status`);
            console.log('Status Response:', status2.data);

            // 4. Open Escrow
            console.log('\n[TEST] Opening Escrow...');
            const escrow = await axios.post(`${BASE_URL}/escrow/open`);
            console.log('Escrow Response:', escrow.data);
        }, 1500);

    } catch (err) {
        console.error('Test Failed:', err.message);
    }
}

test();
