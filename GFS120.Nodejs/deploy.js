const SftpClient = require('ssh2-sftp-client');
const { Client } = require('ssh2');
const path = require('path');
const fs = require('fs');

const config = {
    host: '192.168.88.156',
    port: 22,
    username: 'nacho',
    password: '123',
    readyTimeout: 20000,
    tryKeyboard: true, // Try keyboard-interactive if password fails
    debug: (msg) => console.log('[SSH DEBUG]', msg)
};

const remotePath = '/home/nacho/Desktop/JudasInterface';

async function main() {
    console.log('[INIT] Starting EXPLICIT deployment with tryKeyboard...');

    // STEP 1: PRE-FLIGHT
    try {
        await runRemotePreFlight();
    } catch (err) {
        console.error('[PRE-FLIGHT] Warning/Error:', err.message);
        // Continue?
    }

    // STEP 2: UPLOAD (Explicit Files)
    const sftp = new SftpClient();
    try {
        console.log(`[CONNECT] Connecting SFTP to ${config.host}...`);
        await sftp.connect(config);

        console.log('[SFTP] Connected.');

        // Ensure remote exists
        await sftp.mkdir(remotePath, true);

        // Files to upload
        const files = ['server.js', 'package.json', 'Dockerfile', 'docker-compose.yml', '.env'];

        for (const file of files) {
            const localFile = path.join(__dirname, file);
            if (fs.existsSync(localFile)) {
                console.log(`[UPLOAD] Sending ${file}...`);
                await sftp.fastPut(localFile, remotePath + '/' + file);
            }
        }

        // Upload public directory
        const publicLocal = path.join(__dirname, 'public');
        if (fs.existsSync(publicLocal)) {
            console.log(`[UPLOAD] Sending public directory...`);
            const existsTarget = await sftp.exists(remotePath + '/public');
            if (!existsTarget) await sftp.mkdir(remotePath + '/public');
            await sftp.uploadDir(publicLocal, remotePath + '/public');
        }

        console.log(`[DONE] File transfer complete.`);
        await sftp.end();

    } catch (err) {
        console.error(`[SFTP ERROR] ${err.message}`);
        if (sftp) sftp.end();
        return;
    }

    // STEP 3: START SERVER & VERIFY
    await runRemoteStart();
}

function runRemotePreFlight() {
    return new Promise((resolve, reject) => {
        const conn = new Client();
        console.log('[SSH] Connecting for Pre-Flight checks...');

        conn.on('ready', () => {
            console.log('[SSH] Pre-Flight Ready.');
            conn.exec(`
                echo "[REMOTE] Stopping existing processes..."
                pkill -f "node server.js" || echo "No process running."
                mkdir -p ${remotePath}
            `, (err, stream) => {
                if (err) { conn.end(); reject(err); }
                else stream.on('close', () => { conn.end(); resolve(); });
            });
        }).on('error', (err) => {
            reject(err);
        }).connect(config);
    });
}

function runRemoteStart() {
    return new Promise((resolve, reject) => {
        const conn = new Client();
        console.log('[SSH] Connecting to Start Server...');

        conn.on('ready', () => {
            console.log('[SSH] Ready to Start.');
            const cmd = `
                cd ${remotePath} && 
                if command -v docker >/dev/null 2>&1; then
                    echo "Using Docker Compose..."
                    docker compose down || true
                    docker compose up -d --build
                else
                    echo "Using Node.js..."
                    if [ ! -d "node_modules" ]; then npm install --production; fi
                    nohup node server.js > server.log 2>&1 &
                fi
            `;

            conn.exec(cmd, (err, stream) => {
                if (err) { conn.end(); reject(err); return; }
                stream.on('close', (code) => {
                    console.log(`[SSH] Start Finished (Code ${code})`);
                    // VERIFY
                    const checkCmd = 'sleep 5 && curl -s http://localhost:8080/api/status || echo "[VERIFY] Check Failed"';
                    conn.exec(checkCmd, (err2, stream2) => {
                        if (err2) { conn.end(); resolve(); return; }
                        stream2.on('data', d => process.stdout.write('[VERIFY] ' + d))
                            .on('close', () => { conn.end(); resolve(); });
                    });
                }).on('data', d => process.stdout.write('[REMOTE] ' + d));
            });
        }).on('error', err => reject(err)).connect(config);
    });
}

main();
