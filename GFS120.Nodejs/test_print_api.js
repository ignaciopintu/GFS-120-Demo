const axios = require('axios');

async function test() {
    try {
        const payload = {
            amount: 1000,
            currency: "$",
            transaction_id: "TEST-1234",
            machine_id: "GFS-120",
            user: "test_user",
            timestamp: new Date().toISOString()
        };
        console.log("Sending...");
        const res = await axios.post('http://localhost:8080/deposit', payload);
        console.log("Response:", res.data);
    } catch (e) {
        console.error("Error:", e.response ? e.response.data : e.message);
    }
}
test();
