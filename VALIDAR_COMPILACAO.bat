@echo off
chcp 65001 >nul
setlocal
cd /d "%~dp0"
echo ===============================================
echo Plataforma de Jogos - Validar .NET 11 (WinForms)
echo ===============================================
echo Pasta: %CD%
echo.
if not exist "PlataformaJogos.sln" (
    echo ERRO: PlataformaJogos.sln nao encontrado.
    goto ERRO
)
echo === SDKs instalados ===
dotnet --list-sdks
if errorlevel 1 goto ERRO
echo.
echo === Runtimes instalados ===
dotnet --list-runtimes
if errorlevel 1 goto ERRO
echo.
echo === Restaurando pacotes NuGet ===
dotnet restore "PlataformaJogos.sln"
if errorlevel 1 goto ERRO
echo.
echo === Compilando .NET 11 ===
dotnet build "PlataformaJogos.sln" -c Debug --no-restore
if errorlevel 1 goto ERRO
echo.
echo SUCESSO! Para executar:
echo dotnet run --project "PlataformaJogos.WinForms\PlataformaJogos.WinForms.csproj" -c Debug --no-build
echo.
pause
exit /b 0
:ERRO
echo.
echo FALHA na validacao. Verifique o SDK .NET 11, a carga de trabalho
 echo Desenvolvimento para desktop com .NET, o NuGet e os erros acima.
pause
exit /b 1
