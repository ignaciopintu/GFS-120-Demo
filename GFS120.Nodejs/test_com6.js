const { SerialPort } = require('serialport');

console.log('🔍 Testing COM6 connection...\n');

const port = new SerialPort({
    path: 'COM6',
    baudRate: 2400,
    dataBits: 7,
    parity: 'even',
    stopBits: 1,
    autoOpen: false
});

port.open((err) => {
    if (err) {
        console.error('❌ ERROR opening COM6:');
        console.error('   Message:', err.message);
        console.error('   Code:', err.code || 'N/A');
        console.error('   Path:', err.path || 'N/A');
        console.error('\n💡 Possible causes:');
        console.error('   1. Another program is using COM6');
        console.error('   2. COM6 does not exist');
        console.error('   3. Permission issues');
        console.error('   4. Cable not connected');
        process.exit(1);
    }

    console.log('✅ Successfully opened COM6!');
    console.log('   Baud Rate: 2400');
    console.log('   Data Bits: 7');
    console.log('   Parity: Even');
    console.log('   Stop Bits: 1');

    port.close();
    console.log('\n✅ Test completed successfully. COM6 is available.');
    process.exit(0);
});
