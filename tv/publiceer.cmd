@echo off
rem Zet de nieuwste versie van IntermixTV in de updatemap. Elke tv-pc neemt hem daarna vanzelf over
rem (binnen ongeveer 10 minuten, zodra er geen presentatie speelt).
rem Gebruik: publiceer.cmd            -> naar <Bron>\IntermixTV-programma (Bron uit IntermixTV.ini)
rem          publiceer.cmd "\\nas\map" -> naar die map
setlocal
cd /d "%~dp0"
set "DOEL=%~1"
if "%DOEL%"=="" for /f "tokens=1,* delims==" %%a in ('findstr /b /i "Bron=" IntermixTV.ini') do set "DOEL=%%b\IntermixTV-programma"
if "%DOEL%"=="" (echo Geen map opgegeven en geen Bron in IntermixTV.ini gevonden. & exit /b 1)

call "%~dp0bouw.cmd" || exit /b 1
if not exist "%DOEL%" mkdir "%DOEL%"
if not exist "%DOEL%\fonts" mkdir "%DOEL%\fonts"

copy /y player.html "%DOEL%\" >nul
copy /y editor.html "%DOEL%\" >nul
copy /y slides.js "%DOEL%\" >nul
copy /y *.png "%DOEL%\" >nul
if exist fonts copy /y fonts\*.* "%DOEL%\fonts\" >nul
rem Installatiebestanden voor nieuwe tv-pc's, met instellingen die naar de bovenliggende map wijzen
copy /y installeer.cmd "%DOEL%\" >nul
copy /y verwijder.cmd "%DOEL%\" >nul
copy /y automatisch-aanmelden.cmd "%DOEL%\" >nul
for %%p in ("%DOEL%\..") do set "BRONMAP=%%~fp"
powershell -NoProfile -Command "$t = Get-Content -Raw 'IntermixTV.ini'; $t = $t -replace '(?m)^Bron=.*$', ('Bron=' + $env:BRONMAP) -replace '(?m)^Converteren=.*$', 'Converteren=nee' -replace '(?m)^WachtMinuten=.*$', 'WachtMinuten=5' -replace '(?m)^(Bezoeker|BezoekerDatum|PauzeTot|Afspelen|OvergeslagenUpdate)=.*$', '$1='; [IO.File]::WriteAllText($env:DOEL + '\IntermixTV.ini', $t)"
rem Het programma als laatste, eerst onder een tijdelijke naam zodat een tv nooit een half bestand ziet
copy /y IntermixTV.exe "%DOEL%\~IntermixTV.exe" >nul
move /y "%DOEL%\~IntermixTV.exe" "%DOEL%\IntermixTV.exe" >nul

echo Gepubliceerd naar %DOEL%
