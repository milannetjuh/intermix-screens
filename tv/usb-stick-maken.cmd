@echo off
rem Zet Intermix TV met de dia's op een USB-stick, voor een tv-pc die niet bij de NAS kan.
rem Draai dit op een pc die wel bij de NAS kan, vanuit de map IntermixTV-programma op de NAS.
rem Op de tv-pc: dubbelklik op de stick op "Intermix TV installeren.cmd" (= installeer.cmd). Die ziet de map Inhoud
rem en speelt dan de dia's van de stick af, zonder NAS. Nieuwe dia's? Maak de stick opnieuw en installeer nog eens.
setlocal EnableDelayedExpansion
title Intermix TV op een USB-stick zetten
pushd "%~dp0"
if not exist IntermixTV.exe (echo   IntermixTV.exe staat niet in deze map. Start dit vanuit IntermixTV-programma op de NAS. & pause & exit /b 1)
set "BRON="
for /f "tokens=1,* delims==" %%a in ('findstr /b /i "Bron=" IntermixTV.ini') do set "BRON=%%b"
if not defined BRON (echo   Geen Bron in IntermixTV.ini gevonden. & pause & exit /b 1)
if not exist "%BRON%\" (echo   De map met de dia's is niet bereikbaar: %BRON% & pause & exit /b 1)

echo.
echo   Intermix TV op een USB-stick zetten
echo   -----------------------------------
echo.
echo   Welke dia's moeten op de stick?
echo.
echo     0   De gedeelde dia's (Alle tv's)
set "N=0"
if exist "%BRON%\Per tv\" for /d %%d in ("%BRON%\Per tv\*") do (
  if exist "%%d\dias.json" (
    set /a N+=1
    set "TV!N!=%%~nxd"
    echo     !N!   De dia's van %%~nxd
  )
)
echo.
set "KEUZE=0"
set /p "KEUZE=  Typ het nummer en druk op Enter (leeg = 0): "
set "SRC=%BRON%"
set "WAT=de gedeelde dia's"
if not "%KEUZE%"=="0" (
  if not defined TV%KEUZE% (echo   Dat nummer staat er niet bij. & pause & exit /b 1)
  for %%k in (%KEUZE%) do set "NAAM=!TV%%k!"
  set "SRC=%BRON%\Per tv\!NAAM!"
  set "WAT=de dia's van !NAAM!"
)

echo.
echo   USB-sticks in deze pc:
powershell -NoProfile -Command "Get-CimInstance Win32_LogicalDisk -Filter 'DriveType=2' | ForEach-Object { '    ' + $_.DeviceID + '  ' + $_.VolumeName + '  (' + [math]::Round($_.FreeSpace/1GB,1) + ' GB vrij)' }" <nul
echo.
echo   Geen stick in deze pc (of een USB-C-stick zonder poort)? Typ dan zip: dan komt alles in
echo   een zip-bestand op het bureaublad, dat je via je telefoon of een andere pc op de stick zet.
echo.
set "STICK="
set /p "STICK=  Letter van de stick (bijv. E), of zip: "
if not defined STICK (echo   Geen letter getypt. & pause & exit /b 1)
set "ZIP="
if /i "%STICK%"=="zip" goto zipmap
set "STICK=%STICK::=%"
set "STICK=%STICK:\=%"
set "STICK=%STICK:~0,1%"
if not exist "%STICK%:\" (echo   Station %STICK%: niet gevonden. & pause & exit /b 1)
if /i "%STICK%"=="C" (echo   Dat is de vaste schijf van deze pc, geen USB-stick. & pause & exit /b 1)
set "DOEL=%STICK%:\Intermix TV"
set "TOP=%STICK%:"
goto kopieren

:zipmap
set "ZIP=1"
for /f "delims=" %%d in ('powershell -NoProfile -Command "[Environment]::GetFolderPath('Desktop')" ^<nul') do set "BUREAUBLAD=%%d"
set "TOP=%TEMP%\IntermixTV-stick-%RANDOM%"
if exist "%TOP%" rd /s /q "%TOP%"
mkdir "%TOP%"
set "DOEL=%TOP%\Intermix TV"

:kopieren

echo.
echo   Bezig met kopieren naar %DOEL% ...
rem Het programma (zonder logboeken en de editor-cache van deze map)
robocopy "%~dp0." "%DOEL%" /E /R:2 /W:2 /NFL /NDL /NJH /NJS /NP /XD logboeken edge-editor /XF log.txt Thumbs.db *.lnk usb-stick-maken.cmd >nul
if errorlevel 8 goto mislukt
rem De dia's: dias.json en de afbeeldingen en video's, niet de PowerPoint-bestanden zelf (die zijn al omgezet naar video)
robocopy "%SRC%" "%DOEL%\Inhoud" /PURGE /R:2 /W:2 /NFL /NDL /NJH /NJS /NP /XF Thumbs.db *.lnk *.pptx ~* *.nieuw *.kopie >nul
if errorlevel 8 goto mislukt
if exist "%BRON%\Fotofeed\" (
  robocopy "%BRON%\Fotofeed" "%DOEL%\Inhoud\Fotofeed" foto-*.jpg /PURGE /R:2 /W:2 /NFL /NDL /NJH /NJS /NP >nul
  if errorlevel 8 goto mislukt
)
rem Snelkoppeling bovenaan de stick, zodat je niet hoeft te zoeken
(echo @echo off& echo call "%%~dp0Intermix TV\installeer.cmd" %%*)> "%TOP%\Intermix TV installeren.cmd"
echo %DATE% %TIME:~0,5%  %WAT%> "%DOEL%\Inhoud\~op-de-stick-gezet.txt"

if defined ZIP (
  set "ZIPBESTAND=%BUREAUBLAD%\Intermix TV voor de stick.zip"
  if exist "!ZIPBESTAND!" del /q "!ZIPBESTAND!"
  powershell -NoProfile -Command "Compress-Archive -Path ($env:TOP + '\*') -DestinationPath $env:ZIPBESTAND" <nul
  rd /s /q "%TOP%"
  if not exist "!ZIPBESTAND!" goto mislukt
  echo.
  echo   Klaar: "!ZIPBESTAND!"
  echo   met Intermix TV en %WAT%.
  echo.
  echo   1. Zet de zip op de stick ^(bijv. via OneDrive en de Bestanden-app op je telefoon^).
  echo   2. Op de tv-pc: zet de zip op het bureaublad, klik er met rechts op en kies Alles uitpakken.
  echo   3. Dubbelklik in de uitgepakte map op "Intermix TV installeren.cmd" en kies 1 ^(Tv-scherm^).
  echo.
  popd
  pause
  exit /b 0
)
echo.
echo   Klaar. Op de stick staat Intermix TV met %WAT%.
echo.
echo   Op de tv-pc:
echo     1. Steek de stick erin.
echo     2. Dubbelklik op de stick op "Intermix TV installeren.cmd" en kies 1 (Tv-scherm).
echo     3. Daarna mag de stick eruit.
echo.
echo   Nieuwe dia's later? Draai dit opnieuw en installeer nog eens vanaf de stick.
echo.
popd
pause
exit /b 0

:mislukt
echo.
echo   Kopieren naar de stick is NIET gelukt. Staat er genoeg ruimte op de stick, en zit hij er nog in?
echo.
popd
pause
exit /b 1
