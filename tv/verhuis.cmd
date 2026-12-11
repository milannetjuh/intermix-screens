@echo off
rem Verhuist de map met dia's naar een nieuwe plek, zonder langs elke tv te gaan.
rem Gebruik (vanuit de map IntermixTV-programma op de NAS):  verhuis.cmd "\\nas\nieuwe\map\Intermix TV"
rem - Kopieert alles uit de huidige map naar de nieuwe (de huidige blijft staan)
rem - Zet VERHUISD.txt in de huidige map. Elke tv en elke editor-pc leest dat binnen een minuut
rem   en gaat voortaan in de nieuwe map kijken. Ook programma-updates komen dan uit de nieuwe map.
rem - Haal de oude map pas weg als alle tv's verhuisd zijn (zie IntermixTV-programma\logboeken).
setlocal
if "%~1"=="" (echo Gebruik: verhuis.cmd "nieuwe map" & pause & exit /b 1)
for %%p in ("%~dp0..") do set "OUD=%%~fp"
set "NIEUW=%~1"
if /i "%OUD%"=="%NIEUW%" (echo De nieuwe map is dezelfde als de huidige. & pause & exit /b 1)
echo Van:  %OUD%
echo Naar: %NIEUW%
choice /m "Doorgaan"
if errorlevel 2 exit /b 1
robocopy "%OUD%" "%NIEUW%" /E /R:2 /W:2 /XF VERHUISD.txt /NFL /NDL /NJH /NP
if errorlevel 8 (echo Kopieren mislukt. Er is niets veranderd. & pause & exit /b 1)
> "%OUD%\VERHUISD.txt" echo %NIEUW%
>> "%OUD%\VERHUISD.txt" echo # De dia's van Intermix TV staan nu in de map hierboven. Tv's en editors volgen dit vanzelf.
echo.
echo Klaar. De tv's gaan binnen een paar minuten in de nieuwe map kijken.
echo Vergeet niet: PubliceerNaar en SpiegelNaar in je eigen IntermixTV.ini aanpassen.
pause
