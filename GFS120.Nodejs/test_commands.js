const axios = require('axios');

const BASE_URL = 'http://localhost:8080';

async function testCommands() {
    console.log('\n🧪 TESTING ALL GFS120 COMMANDS\n');

    try {
        // 1. RESET
        console.log('1️⃣  RESET (010) - Resetea contadores');
        let res = await axios.post(`${BASE_URL}/api/reset`);
        console.log('   ✅', res.data);
        await sleep(1000);

        // 2. MODE MIX
        console.log('\n2️⃣  MODE MIX (012) - Modo Mixed');
        res = await axios.post(`${BASE_URL}/api/mode-mix`);
        console.log('   ✅', res.data);
        await sleep(1000);

        // 3. START
        console.log('\n3️⃣  START (014) - Inicia conteo');
        res = await axios.post(`${BASE_URL}/api/start`);
        console.log('   ✅', res.data);
        await sleep(1000);

        // 4. MODE CNT
        console.log('\n4️⃣  MODE CNT (017) - Modo Count');
        res = await axios.post(`${BASE_URL}/api/mode-cnt`);
        console.log('   ✅', res.data);
        await sleep(1000);

        // 5. STATUS
        console.log('\n5️⃣  STATUS - Consulta estado actual');
        res = await axios.get(`${BASE_URL}/api/status`);
        console.log('   ✅', JSON.stringify(res.data, null, 2));

        console.log('\n✅ TODOS LOS COMANDOS EJECUTADOS CORRECTAMENTE\n');

    } catch (error) {
        console.error('❌ Error:', error.message);
    }
}

function sleep(ms) {
    return new Promise(resolve => setTimeout(resolve, ms));
}

testCommands();
