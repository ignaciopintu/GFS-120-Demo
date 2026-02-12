$RemoteUser = "nacho"
$RemoteHost = "192.168.88.156"
$RemotePath = "/home/nacho/Desktop/JudasInterface"

Write-Host "Deploying to $RemoteHost..." -ForegroundColor Cyan

# Ensure remote user provides password if not using keys
Write-Host "NOTE: You may need to enter the password '123' multiple times." -ForegroundColor Yellow

# Create remote directory
Write-Host "Creating remote directory..."
ssh $RemoteUser@$RemoteHost "mkdir -p $RemotePath/public"

# Copy files
$Files = @("server.js", "package.json", "Dockerfile", "docker-compose.yml", ".env")
foreach ($File in $Files) {
    if (Test-Path "$PSScriptRoot\$File") {
        Write-Host "Uploading $File..." -ForegroundColor Green
        scp "$PSScriptRoot\$File" "$RemoteUser@$RemoteHost`:$RemotePath/$File"
    }
}

# Copy Public folder contents (recursive)
if (Test-Path "$PSScriptRoot\public") {
    Write-Host "Uploading public directory..." -ForegroundColor Green
    scp -r "$PSScriptRoot\public\*" "$RemoteUser@$RemoteHost`:$RemotePath/public/"
}

# Execute commands
Write-Host "Executing remote commands (npm install / docker build)..." -ForegroundColor Cyan
$Cmd = @"
cd $RemotePath && 
if command -v docker >/dev/null 2>&1; then
    echo '[REMOTE] Using Docker Compose...'
    docker compose down || true
    docker compose up -d --build
else
    echo '[REMOTE] Using Node.js...'
    if [ ! -d 'node_modules' ]; then npm install --production; fi
    pkill -f 'node server.js' || true
    nohup node server.js > server.log 2>&1 &
    echo '[REMOTE] Server started in background.'
fi
"@

ssh $RemoteUser@$RemoteHost $Cmd

Write-Host "Deployment Complete. Checking Status..." -ForegroundColor Cyan
Start-Sleep -Seconds 5
ssh $RemoteUser@$RemoteHost "curl -s http://localhost:8080/api/status"
