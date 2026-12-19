@echo off
setlocal
cd /d "%~dp0"
echo Preparando API de Reclamos...
echo Se utilizara ReclamosDB en la instancia indicada en appsettings.json.
echo.
where dotnet >nul 2>nul
if errorlevel 1 goto sin_dotnet
dotnet restore ApiReclamos.sln
if errorlevel 1 goto error
dotnet build ApiReclamos.sln --no-restore
if errorlevel 1 goto error
dotnet run --project ApiReclamos/ApiReclamos.vbproj --no-build -- --preparar-db
if errorlevel 1 goto error
echo.
echo Preparacion completada. Ejecuta 02_Iniciar.cmd.
pause
exit /b 0
:sin_dotnet
echo No se encontro dotnet. Instala el SDK de .NET 10.
pause
exit /b 1
:error
echo.
echo No se completo la preparacion. Revisa el error mostrado arriba.
echo Verifica la instancia de SQL Server y los permisos de la cuenta de Windows.
pause
exit /b 1
