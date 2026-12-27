@echo off
chcp 65001 >nul
cd /d "%~dp0"
echo Compilando Bolha...
"C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /target:winexe /out:Bolha.exe /reference:System.Windows.Forms.dll /reference:System.Drawing.dll Bolha.cs
if errorlevel 1 (
  echo.
  echo ERRO na compilacao. Veja a mensagem acima.
  pause
  exit /b 1
)
echo.
echo Pronto! Bolha.exe criado.
echo Execute o Bolha.exe para usar.
pause
