const SftpClient = require('ssh2-sftp-client');
const { Client } = require('ssh2');
const path = require('path');
const fs = require('fs');

const config = {
    host: '192.168.88.156',
    port: 22,
    username: 'nacho',
    password: '123',
    readyTimeout: 120000, // 2 minutes
    tryKeyboard: true,
    debug: (msg) => { } // Disable noisy debug
};

const remotePath = '/home/nacho/JudasInterface';

async function main() {
    console.log('[INIT] Starting ROBUST deployment...');

    // STEP 1: PRE-FLIGHT (Try but don't fail hard)
    try {
        await runRemotePreFlight();
    } catch (err) {
        console.error('[PRE-FLIGHT] Skipped/Failed:', err.message);
    }

    // STEP 2: UPLOAD
    const sftp = new SftpClient();
    try {
        console.log(`[SFTP] Connecting...`);
        await sftp.connect(config);
        console.log('[SFTP] Connected.');

        // Ensure remote root exists
        await sftp.mkdir(remotePath, true);

        // Upload Root Files
        const files = ['server.js', 'serialManager.js', 'package.json', 'Dockerfile', 'docker-compose.yml', '.env'];
        for (const file of files) {
            const localFile = path.join(__dirname, file);
            if (fs.existsSync(localFile)) {
                console.log(`[UPLOAD] ${file}`);
                await sftp.fastPut(localFile, remotePath + '/' + file);
            }
        }

        // Upload Dirs Recursive
        await walkAndUpload(sftp, path.join(__dirname, 'public'), remotePath + '/public');
        await walkAndUpload(sftp, path.join(__dirname, 'parser'), remotePath + '/parser');

        console.log(`[DONE] Transfer complete.`);
        await sftp.end();

    } catch (err) {
        console.error(`[SFTP ERROR] ${err.message}`);
        if (sftp) sftp.end();
        return;
    }

    // STEP 3: START
    await runRemoteStart();
}

async function walkAndUpload(sftp, localDir, remoteDir) {
    if (!fs.existsSync(localDir)) return;

    // Ensure remote dir
    const exists = await sftp.exists(remoteDir);
    if (!exists) await sftp.mkdir(remoteDir, true);

    const items = fs.readdirSync(localDir);
    for (const item of items) {
        const localPath = path.join(localDir, item);
        const remotePath = remoteDir + '/' + item.replace(/\\/g, '/');

        if (fs.statSync(localPath).isDirectory()) {
            await walkAndUpload(sftp, localPath, remotePath);
        } else {
            // console.log(`[UPLOAD] ${item}`); // Quiet
            await sftp.fastPut(localPath, remotePath);
        }
    }
}

function runRemotePreFlight() {
    return new Promise((resolve, reject) => {
        const conn = new Client();
        conn.on('ready', () => {
            conn.exec(`mkdir -p ${remotePath} && pkill -f "node server.js" || true`, (err, stream) => {
                if (err) { conn.end(); resolve(); return; }
                stream.on('close', () => { conn.end(); resolve(); });
            });
        }).on('error', (err) => {
            conn.end(); reject(err);
        }).connect({ ...config, readyTimeout: 30000 }); // Short timeout for pre-flight
    });
}

function runRemoteStart() {
    return new Promise((resolve, reject) => {
        const conn = new Client();
        console.log('[SSH] Starting Server...');
        conn.on('ready', () => {
            const cmd = `cd ${remotePath} && npm install --production && nohup node server.js > server.log 2>&1 &`;
            conn.exec(cmd, (err, stream) => {
                if (err) { conn.end(); reject(err); return; }
                stream.on('close', () => {
                    console.log('[SSH] Start command sent.');
                    // VERIFY
                    const checkCmd = 'sleep 5 && curl -s http://localhost:8080/api/status || echo "[VERIFY] Check Failed"';
                    conn.exec(checkCmd, (err2, stream2) => {
                        if (err2) { conn.end(); resolve(); return; }
                        stream2.on('data', d => process.stdout.write('[VERIFY] ' + d))
                            .on('close', () => {
                                conn.end();
                                resolve();
                            });
                    });
                });
            });
        }).on('error', err => { console.error('SSH Error:', err.message); resolve(); }) // Don't crash
            .connect(config);
    });
}

main();
