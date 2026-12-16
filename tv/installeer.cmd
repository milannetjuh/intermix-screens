@echo off
rem Installeert IntermixTV voor de ingelogde gebruiker. Geen beheerdersrechten nodig.
rem   installeer.cmd          -> vraagt: tv-scherm of dia's maken (zo start de snelkoppeling "Intermix TV installeren")
rem   installeer.cmd tv       -> tv-pc: diavoorstelling als screensaver (plus instellingen en editor)
rem   installeer.cmd editor   -> pc van marketing: alleen de editor, geen diavoorstelling
rem - Kopieert de bestanden naar %USERPROFILE%\IntermixTV
rem - Zet een snelkoppeling in Opstarten, zodat het na het inloggen vanzelf start
rem - Start het programma (een tv-pc stelt daarna zelf een wachthond in die het herstart als het stopt)
setlocal
set "DOEL=%USERPROFILE%\IntermixTV"
set "ROL=tv"
if /i "%~1"=="editor" set "ROL=editor"
if /i "%~1"=="tv" goto gekozen
if /i "%~1"=="editor" goto gekozen
rem Zonder keuze (via de snelkoppeling "Intermix TV installeren"): vragen wat deze pc doet
title Intermix TV installeren
echo.
echo   Intermix TV installeren
echo   -----------------------
echo.
echo   Wat doet deze pc?
echo.
echo     1   Tv-scherm     deze pc laat de dia's zien op een tv
echo     2   Dia's maken   alleen de editor, hier speelt niets af
echo.
choice /c 12 /n /m "  Typ 1 of 2: "
if errorlevel 2 set "ROL=editor"
echo.
echo   Bezig met installeren...
:gekozen
rem pushd werkt ook vanaf een netwerkmap (\\server\map)
pushd "%~dp0"
if not exist IntermixTV.exe (echo IntermixTV.exe ontbreekt. Draai eerst bouw.cmd. & pause & exit /b 1)
rem Staat er een map Inhoud naast (USB-stick van usb-stick-maken.cmd)? Dan speelt deze pc die dia's af, zonder NAS
set "OFFLINE="
if exist "Inhoud\dias.json" set "OFFLINE=1"

rem Intermix TV stoppen (ook de wachthond, die hem anders binnen 5 minuten weer start) en wachten tot hij echt weg is
schtasks /end /tn "IntermixTV wachthond" >nul 2>&1
taskkill /im IntermixTV.exe /f >nul 2>&1
for /l %%i in (1,1,10) do (
  tasklist /fi "imagename eq IntermixTV.exe" 2>nul | find /i "IntermixTV.exe" >nul && (taskkill /im IntermixTV.exe /f >nul 2>&1 & timeout /t 1 /nobreak >nul)
)
if not exist "%DOEL%" mkdir "%DOEL%"
rem Het programma eerst: lukt dat niet, dan heeft het geen zin om verder te gaan
set "GELUKT="
for /l %%i in (1,1,5) do if not defined GELUKT (
  copy /y IntermixTV.exe "%DOEL%\" >nul 2>&1 && set "GELUKT=1"
  if not defined GELUKT timeout /t 2 /nobreak >nul
)
if not defined GELUKT goto mislukt
copy /y player.html "%DOEL%\" >nul
copy /y slides.js "%DOEL%\" >nul
copy /y editor.html "%DOEL%\" >nul
copy /y editor-oud.html "%DOEL%\" >nul
copy /y instellingen.html "%DOEL%\" >nul
if exist handleiding.html copy /y handleiding.html "%DOEL%\" >nul
copy /y *.png "%DOEL%\" >nul
if exist IntermixTV.ico copy /y IntermixTV.ico "%DOEL%\" >nul
if exist fonts (if not exist "%DOEL%\fonts" mkdir "%DOEL%\fonts") & copy /y fonts\*.* "%DOEL%\fonts\" >nul
rem Bestaande instellingen houden, maar wel de bronmap van deze installatiemap overnemen (voor als de map verhuisd is)
if not defined OFFLINE if exist "%DOEL%\IntermixTV.ini" powershell -NoProfile -Command "$b = (Select-String -Path 'IntermixTV.ini' -Pattern '^Bron=' | Select-Object -First 1).Line; if ($b) { $p = $env:DOEL + '\IntermixTV.ini'; $t = [IO.File]::ReadAllText($p); $t = [regex]::Replace($t, '(?m)^Bron=.*$', $b.Replace('$', '$$')); [IO.File]::WriteAllText($p, $t) }"
rem Bestaande instellingen niet overschrijven
if not exist "%DOEL%\IntermixTV.ini" copy /y IntermixTV.ini "%DOEL%\" >nul 2>&1
if not exist "%DOEL%\IntermixTV.ini" goto mislukt
if defined OFFLINE (
  robocopy "Inhoud" "%DOEL%\Inhoud" /MIR /R:2 /W:2 /NFL /NDL /NJH /NJS /NP >nul
  if errorlevel 8 goto mislukt
  powershell -NoProfile -Command "$p = $env:DOEL + '\IntermixTV.ini'; $t = [IO.File]::ReadAllText($p); $b = $env:DOEL + '\Inhoud'; foreach ($kv in @(@('Bron', $b), @('Bijwerken', 'nee'), @('UpdateMap', ''), @('PubliceerNaar', ''), @('SpiegelNaar', ''), @('FotoMap', ''), @('Converteren', 'nee'))) { $k = $kv[0]; $v = $kv[1]; if ($t -match ('(?m)^' + $k + '=')) { $t = [regex]::Replace($t, '(?m)^' + $k + '=.*$', ($k + '=' + $v).Replace('$', '$$')) } else { $t = $t.TrimEnd() + [Environment]::NewLine + $k + '=' + $v + [Environment]::NewLine } }; [IO.File]::WriteAllText($p, $t)"
  if errorlevel 1 goto mislukt
)
rem Rol vastleggen: editor of tv
powershell -NoProfile -Command "$p = $env:DOEL + '\IntermixTV.ini'; $t = [IO.File]::ReadAllText($p); $r = if ($env:ROL -eq 'editor') { 'editor' } else { '' }; if ($t -match '(?m)^Rol=') { $t = [regex]::Replace($t, '(?m)^Rol=.*$', 'Rol=' + $r) } else { $t = $t.TrimEnd() + [Environment]::NewLine + [Environment]::NewLine + '# tv (leeg) of editor: alleen de editor, geen diavoorstelling' + [Environment]::NewLine + 'Rol=' + $r + [Environment]::NewLine }; [IO.File]::WriteAllText($p, $t)"

powershell -NoProfile -Command "$s=(New-Object -ComObject WScript.Shell).CreateShortcut([Environment]::GetFolderPath('Startup')+'\IntermixTV.lnk'); $s.TargetPath='%DOEL%\IntermixTV.exe'; $s.WorkingDirectory='%DOEL%'; $s.Save()"
if "%ROL%"=="editor" (
  powershell -NoProfile -Command "foreach ($d in @([Environment]::GetFolderPath('Desktop'), [Environment]::GetFolderPath('Programs'))) { $s=(New-Object -ComObject WScript.Shell).CreateShortcut($d+'\Intermix TV dia''s bewerken.lnk'); $s.TargetPath='%DOEL%\IntermixTV.exe'; $s.Arguments='/editor'; $s.WorkingDirectory='%DOEL%'; $s.IconLocation='%DOEL%\IntermixTV.ico,0'; $s.Save() }"
  schtasks /delete /f /tn "IntermixTV wachthond" >nul 2>&1
  start "" /d "%DOEL%" "%DOEL%\IntermixTV.exe" /editor
  echo.
  echo De editor van Intermix TV is geinstalleerd in %DOEL%.
  echo Open hem met "Intermix TV dia's bewerken" op het bureaublad of via het icoon naast de klok.
) else (
  start "" /d "%DOEL%" "%DOEL%\IntermixTV.exe"
  echo.
  echo IntermixTV is geinstalleerd in %DOEL% en start voortaan automatisch.
  if defined OFFLINE echo Deze pc speelt de dia's van de USB-stick af, zonder NAS. De stick mag er nu uit. Nieuwe dia's: maak een nieuwe stick en installeer opnieuw.
  echo De instellingen staan in %DOEL%\IntermixTV.ini.
)
popd
pause
exit /b 0

:mislukt
popd
echo.
echo   -------------------------------------------------------------------
echo   Installeren is NIET gelukt: Windows weigert bestanden te schrijven in
echo   %DOEL%
echo.
echo   Meestal houdt een oud Intermix TV-proces de bestanden nog vast.
echo   Zo los je het op:
echo     1. Start deze pc opnieuw op (Start, Aan/uit, Opnieuw opstarten).
echo     2. Dubbelklik daarna opnieuw op "Intermix TV installeren".
echo.
echo   Lukt het dan nog steeds niet? Kijk in Windows-beveiliging bij
echo   Bescherming tegen virussen en bedreigingen, Beveiligingsgeschiedenis,
echo   of IntermixTV.exe is tegengehouden, en geef dat door.
echo   -------------------------------------------------------------------
echo.
pause
exit /b 1
