@echo off
chcp 65001 >nul
title Glory GFS-120 - Terminal de Control
color 0B

echo ======================================================================
echo           GLORY GFS-120 - SISTEMA DE CONTROL Y CONTEO
echo ======================================================================
echo.

:: 1. Verificar si Node.js esta instalado
where node >nul 2>nul
if %ERRORLEVEL% neq 0 (
    color 0C
    echo [ERROR] No se detectó Node.js instalado en este equipo.
    echo.
    echo Para ejecutar este sistema es necesario instalar Node.js (LTS).
    echo Abriendo la página de descarga oficial...
    timeout /t 3 >nul
    start https://nodejs.org/es/download/
    echo.
    echo Una vez instalado Node.js, vuelva a ejecutar este archivo.
    echo.
    pause
    exit /b 1
)

:: 2. Entrar al directorio si es ejecutado desde la raiz
if exist "GFS120.Nodejs" (
    cd GFS120.Nodejs
)

:: 3. Instalar dependencias si no existen
if not exist "node_modules" (
    color 0E
    echo [PRIMER INICIO] Instalando paquetes y librerías necesarias...
    echo Esto tomará solo unos segundos...
    echo.
    call npm install --no-audit --no-fund
    if %ERRORLEVEL% neq 0 (
        color 0C
        echo.
        echo [ERROR] Ocurrió un problema al instalar dependencias.
        echo Verifique su conexión a internet e intente nuevamente.
        pause
        exit /b 1
    )
    echo.
    echo [OK] Dependencias instaladas correctamente.
    echo.
)

:: 4. Abrir el navegador automáticamente en segundo plano
start "" cmd /c "timeout /t 3 /nobreak >nul & start http://localhost:8080"

:: 5. Iniciar el servidor Node.js
color 0A
echo [INICIANDO] Detectando puertos seriales y conectando con Glory GFS-120...
echo.
node start_auto.js

pause
