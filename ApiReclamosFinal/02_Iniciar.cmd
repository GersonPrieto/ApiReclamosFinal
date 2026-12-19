@echo off
setlocal
cd /d "%~dp0"
echo Iniciando API de Reclamos...
echo Cuando aparezca Now listening on, abri http://localhost:5083/swagger
echo Manten esta ventana abierta. Para detener, presiona Ctrl+C.
echo.
dotnet run --project ApiReclamos/ApiReclamos.vbproj
if errorlevel 1 goto error
exit /b 0
:error
echo.
echo La API no pudo iniciarse. Revisa el error mostrado arriba.
pause
exit /b 1
