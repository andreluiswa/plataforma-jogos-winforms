@echo off
chcp 65001 >nul
setlocal
cd /d "%~dp0"
echo ===== Plataforma de Jogos .NET 11 =====
if not exist "PlataformaJogos.sln" (
 echo Solucao nao encontrada nesta pasta.
 pause
 exit /b 1
)
dotnet restore "PlataformaJogos.sln"
if errorlevel 1 goto ERRO
dotnet build "PlataformaJogos.sln" -c Debug --no-restore
if errorlevel 1 goto ERRO
dotnet run --project "PlataformaJogos.WinForms\PlataformaJogos.WinForms.csproj" -c Debug --no-build
if errorlevel 1 goto ERRO
exit /b 0
:ERRO
echo.
echo A execucao falhou. Copie a mensagem de erro exibida acima.
pause
exit /b 1
