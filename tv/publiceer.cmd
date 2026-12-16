@echo off
rem Zet de nieuwste versie van IntermixTV in de updatemap(pen). Elke tv-pc neemt hem daarna vanzelf over
rem (binnen ongeveer 10 minuten, zodra er geen presentatie speelt).
rem Gebruik: publiceer.cmd            -> naar elke map in PubliceerNaar= (gescheiden door |) in IntermixTV.ini,
rem                                     of anders naar <Bron>\IntermixTV-programma
rem          publiceer.cmd "\\nas\map" -> alleen naar die map
setlocal
cd /d "%~dp0"
if not "%~1"=="" (
  call "%~dp0bouw.cmd" || exit /b 1
  call :publiceer "%~1"
  exit /b
)
set "LIJST="
for /f "tokens=1,* delims==" %%a in ('findstr /b /i "PubliceerNaar=" IntermixTV.ini') do set "LIJST=%%b"
if "%LIJST%"=="" for /f "tokens=1,* delims==" %%a in ('findstr /b /i "Bron=" IntermixTV.ini') do set "LIJST=%%b\IntermixTV-programma"
if "%LIJST%"=="" (echo Geen map opgegeven en geen Bron in IntermixTV.ini gevonden. & exit /b 1)
call "%~dp0bouw.cmd" || exit /b 1
set "FOUT=0"
:volgende
for /f "tokens=1,* delims=|" %%a in ("%LIJST%") do (
  call :publiceer "%%a" || set "FOUT=1"
  set "LIJST=%%b"
)
if defined LIJST goto volgende
exit /b %FOUT%

:publiceer
set "DOEL=%~1"
if not exist "%DOEL%" mkdir "%DOEL%"
if not exist "%DOEL%\fonts" mkdir "%DOEL%\fonts"

copy /y player.html "%DOEL%\" >nul
copy /y editor.html "%DOEL%\" >nul
copy /y editor-oud.html "%DOEL%\" >nul
copy /y instellingen.html "%DOEL%\" >nul
copy /y slides.js "%DOEL%\" >nul
copy /y handleiding.html "%DOEL%\" >nul
copy /y *.png "%DOEL%\" >nul
if exist fonts copy /y fonts\*.* "%DOEL%\fonts\" >nul
rem Installatiebestanden voor nieuwe tv-pc's, met instellingen die naar de bovenliggende map wijzen
copy /y installeer.cmd "%DOEL%\" >nul
copy /y installeer-editor.cmd "%DOEL%\" >nul
copy /y verhuis.cmd "%DOEL%\" >nul
copy /y verwijder.cmd "%DOEL%\" >nul
copy /y automatisch-aanmelden.cmd "%DOEL%\" >nul
copy /y usb-stick-maken.cmd "%DOEL%\" >nul
for %%p in ("%DOEL%\..") do set "BRONMAP=%%~fp"
copy /y IntermixTV.ico "%DOEL%\" >nul
rem Snelkoppeling "Intermix TV installeren" naast de dia's: start installeer.cmd, dat vraagt of het een tv-pc of een editor-pc wordt.
rem Icoon uit Windows zelf: Windows laat geen iconen van een netwerkmap zien bij een snelkoppeling op de NAS
powershell -NoProfile -Command "$s = (New-Object -ComObject WScript.Shell).CreateShortcut($env:BRONMAP + '\Intermix TV installeren.lnk'); $s.TargetPath = $env:DOEL + '\installeer.cmd'; $s.WorkingDirectory = $env:DOEL; $s.IconLocation = '%SystemRoot%\System32\imageres.dll,104'; $s.Description = 'Intermix TV op deze pc zetten'; $s.Save()"
powershell -NoProfile -Command "$t = Get-Content -Raw 'IntermixTV.ini'; $t = $t -replace '(?m)^Bron=.*$', ('Bron=' + $env:BRONMAP) -replace '(?m)^Converteren=.*$', 'Converteren=nee' -replace '(?m)^WachtMinuten=.*$', 'WachtMinuten=5' -replace '(?m)^(Bezoeker|BezoekerDatum|PauzeTot|Afspelen|OvergeslagenUpdate|Afgesloten|Rol|WindowsStilGezet|PubliceerNaar|SpiegelNaar|Presenteren|Schermbeveiliging|SchermMappen|SchermPowerPoint)=.*$', '$1='; [IO.File]::WriteAllText($env:DOEL + '\IntermixTV.ini', $t)"
rem Het programma als laatste, eerst onder een tijdelijke naam zodat een tv nooit een half bestand ziet
copy /y bin\IntermixTV.exe "%DOEL%\~IntermixTV.exe" >nul
move /y "%DOEL%\~IntermixTV.exe" "%DOEL%\IntermixTV.exe" >nul || (echo MISLUKT voor %DOEL%: IntermixTV.exe is daar in gebruik. & exit /b 1)

echo Gepubliceerd naar %DOEL%
exit /b 0
