#!/bin/bash

export SSHPASS='123'

# 1. Stop current server & ensure dir exists
sshpass -e ssh -o StrictHostKeyChecking=no nacho@192.168.88.143 'mkdir -p /home/nacho/JudasInterface/GFS120.Nodejs ; pkill -f "node server.js" ; exit 0'

# 2. Sync files
sshpass -e rsync -avz --exclude 'node_modules' --exclude '.git' --exclude 'deploy.js' --exclude 'deploy.sh' ./ nacho@192.168.88.143:/home/nacho/JudasInterface/GFS120.Nodejs/

# 3. Start server
sshpass -e ssh -o StrictHostKeyChecking=no nacho@192.168.88.143 'cd /home/nacho/JudasInterface/GFS120.Nodejs && npm config set strict-ssl false && npm install --production && nohup node server.js > server.log 2>&1 & sleep 2'

echo "Done!"
