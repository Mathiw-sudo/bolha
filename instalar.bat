@echo off
chcp 65001 >nul
cd /d "%~dp0"
echo ============================================
echo  Bolha para Windows - Instalacao
echo ============================================
echo.
echo [1/4] Compilando...
"C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /target:winexe /out:Bolha.exe /reference:System.Windows.Forms.dll /reference:System.Drawing.dll Bolha.cs
if errorlevel 1 (
  echo ERRO na compilacao. Veja a mensagem acima.
  pause
  exit /b 1
)
echo [2/4] Criando pastas de exemplo em Documentos\Bolha\Pastas...
powershell -NoProfile -Command "$base=Join-Path ([Environment]::GetFolderPath('MyDocuments')) 'Bolha\Pastas'; foreach($p in 'Emuladores','Jogos','Ferramentas','Empresa'){ New-Item -ItemType Directory -Force (Join-Path $base $p) | Out-Null }"
echo [3/4] Colocando para iniciar junto com o Windows...
powershell -NoProfile -Command "$s=(New-Object -ComObject WScript.Shell).CreateShortcut([Environment]::GetFolderPath('Startup')+'\Bolha.lnk'); $s.TargetPath='%~dp0Bolha.exe'; $s.WorkingDirectory='%~dp0'; $s.Save()"
echo [4/4] Abrindo o Bolha...
start "" "%~dp0Bolha.exe"
echo.
echo Instalado! As pastas estao na sua area de trabalho.
echo Arraste atalhos para dentro delas. Botao direito numa pasta abre as configuracoes.
pause
