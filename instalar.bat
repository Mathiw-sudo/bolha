@echo off
chcp 65001 >nul
cd /d "%~dp0"
echo ============================================
echo  Bolha - pastas que estouram na tela
echo ============================================
echo.
set "DESTINO=%USERPROFILE%\Desktop\Bolha"
echo [1/3] Removendo versao antiga (suas bolhas e configuracoes sao mantidas)...
taskkill /im Bolha.exe /f >nul 2>&1
if exist "%DESTINO%\Pastas" (
  if exist "%TEMP%\BolhaBackup" rmdir /s /q "%TEMP%\BolhaBackup"
  mkdir "%TEMP%\BolhaBackup"
  xcopy /e /i /q /y "%DESTINO%\Pastas" "%TEMP%\BolhaBackup\Pastas" >nul
  if exist "%DESTINO%\config.txt" copy /y "%DESTINO%\config.txt" "%TEMP%\BolhaBackup\" >nul
  if exist "%DESTINO%\posicoes.txt" copy /y "%DESTINO%\posicoes.txt" "%TEMP%\BolhaBackup\" >nul
)
if exist "%DESTINO%" rmdir /s /q "%DESTINO%"
mkdir "%DESTINO%"
if exist "%TEMP%\BolhaBackup\Pastas" xcopy /e /i /q /y "%TEMP%\BolhaBackup\Pastas" "%DESTINO%\Pastas" >nul
if exist "%TEMP%\BolhaBackup\config.txt" copy /y "%TEMP%\BolhaBackup\config.txt" "%DESTINO%\" >nul
if exist "%TEMP%\BolhaBackup\posicoes.txt" copy /y "%TEMP%\BolhaBackup\posicoes.txt" "%DESTINO%\" >nul
echo Instalando portable em %DESTINO%...
copy /y "Bolha.cs" "%DESTINO%\" >nul
echo [2/3] Compilando...
"C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /target:winexe /out:"%DESTINO%\Bolha.exe" /reference:System.Windows.Forms.dll /reference:System.Drawing.dll "%DESTINO%\Bolha.cs"
if errorlevel 1 (
  echo ERRO na compilacao. Veja a mensagem acima.
  pause
  exit /b 1
)
echo [3/3] Colocando para iniciar junto com o Windows e abrindo...
powershell -NoProfile -Command "$s=(New-Object -ComObject WScript.Shell).CreateShortcut([Environment]::GetFolderPath('Startup')+'\Bolha.lnk'); $s.TargetPath='%DESTINO%\Bolha.exe'; $s.WorkingDirectory='%DESTINO%'; $s.Save()"
start "" "%DESTINO%\Bolha.exe"
echo.
echo Pronto! O Bolha esta na pasta Bolha da sua area de trabalho (portable:
echo pode mover a pasta para onde quiser). Na primeira abertura voce cria
echo suas bolhas e escolhe quais programas vao dentro de cada uma.
pause
