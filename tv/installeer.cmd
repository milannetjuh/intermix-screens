@echo off
rem Installeert IntermixTV voor de ingelogde gebruiker. Geen beheerdersrechten nodig.
rem - Kopieert de bestanden naar %USERPROFILE%\IntermixTV
rem - Zet een snelkoppeling in Opstarten, zodat het na het inloggen vanzelf start
rem - Start het programma
setlocal
set "DOEL=%USERPROFILE%\IntermixTV"
rem pushd werkt ook vanaf een netwerkmap (\\server\map)
pushd "%~dp0"
if not exist IntermixTV.exe (echo IntermixTV.exe ontbreekt. Draai eerst bouw.cmd. & pause & exit /b 1)

taskkill /im IntermixTV.exe /f >nul 2>&1
if not exist "%DOEL%" mkdir "%DOEL%"
copy /y IntermixTV.exe "%DOEL%\" >nul
copy /y player.html "%DOEL%\" >nul
copy /y slides.js "%DOEL%\" >nul
copy /y editor.html "%DOEL%\" >nul
copy /y editor-oud.html "%DOEL%\" >nul
copy /y instellingen.html "%DOEL%\" >nul
copy /y logo-kleur.png "%DOEL%\" >nul
copy /y icoon.png "%DOEL%\" >nul
copy /y icoon-wit.png "%DOEL%\" >nul
copy /y logo-wit.png "%DOEL%\" >nul
if exist fonts (if not exist "%DOEL%\fonts" mkdir "%DOEL%\fonts") & copy /y fonts\*.* "%DOEL%\fonts\" >nul
rem Bestaande instellingen houden, maar wel de bronmap van deze installatiemap overnemen (voor als de map verhuisd is)
if exist "%DOEL%\IntermixTV.ini" powershell -NoProfile -Command "$b = (Select-String -Path 'IntermixTV.ini' -Pattern '^Bron=' | Select-Object -First 1).Line; if ($b) { $p = $env:DOEL + '\IntermixTV.ini'; $t = [IO.File]::ReadAllText($p); $t = [regex]::Replace($t, '(?m)^Bron=.*$', $b.Replace('$', '$$')); [IO.File]::WriteAllText($p, $t) }"
rem Bestaande instellingen niet overschrijven
if not exist "%DOEL%\IntermixTV.ini" copy /y IntermixTV.ini "%DOEL%\" >nul

powershell -NoProfile -Command "$s=(New-Object -ComObject WScript.Shell).CreateShortcut([Environment]::GetFolderPath('Startup')+'\IntermixTV.lnk'); $s.TargetPath='%DOEL%\IntermixTV.exe'; $s.WorkingDirectory='%DOEL%'; $s.Save()"

start "" /d "%DOEL%" "%DOEL%\IntermixTV.exe"
echo.
echo IntermixTV is geinstalleerd in %DOEL% en start voortaan automatisch.
echo De instellingen staan in %DOEL%\IntermixTV.ini.
popd
pause
