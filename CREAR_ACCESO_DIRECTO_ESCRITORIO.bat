@echo off
chcp 65001 >nul
title Crear Acceso Directo - Glory GFS-120
color 0A

echo ======================================================================
echo           CREADOR DE ACCESO DIRECTO - GLORY GFS-120
echo ======================================================================
echo.
echo Creando acceso directo en el Escritorio...

powershell -Command "$s=(New-Object -COM WScript.Shell).CreateShortcut([Environment]::GetFolderPath('Desktop') + '\Glory GFS-120.lnk'); $s.TargetPath='%~dp0INICIAR_GFS120.bat'; $s.WorkingDirectory='%~dp0'; $s.IconLocation='shell32.dll,13'; $s.Save()"

echo.
echo [OK] ¡Acceso directo 'Glory GFS-120' creado con éxito en tu Escritorio!
echo Ya puedes iniciar el sistema con un solo doble clic.
echo.
pause
