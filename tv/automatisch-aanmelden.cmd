@echo off
rem Laat deze tv-pc bij het opstarten zelf aanmelden, zodat Intermix TV meteen kan spelen.
rem Het wachtwoord typ je zelf in het Windows-venster; Windows bewaart het versleuteld.

net session >nul 2>&1
if errorlevel 1 (
  echo Even toestemming vragen als beheerder...
  powershell -NoProfile -Command "Start-Process -FilePath '%~f0' -Verb RunAs"
  exit /b
)

echo.
echo === Automatisch aanmelden voor Intermix TV ===
echo.

rem Zonder dit verbergt Windows 11 het vinkje in het venster hieronder (bij aanmelden met pincode)
reg add "HKLM\SOFTWARE\Microsoft\Windows NT\CurrentVersion\PasswordLess\Device" /v DevicePasswordLessBuildVersion /t REG_DWORD /d 0 /f >nul

rem Windows-updates herstarten de pc alleen buiten 06:00-20:00 (als de tv uit staat), niet midden op de dag
reg add "HKLM\SOFTWARE\Microsoft\WindowsUpdate\UX\Settings" /v SmartActiveHoursState /t REG_DWORD /d 0 /f >nul
reg add "HKLM\SOFTWARE\Microsoft\WindowsUpdate\UX\Settings" /v ActiveHoursStart /t REG_DWORD /d 6 /f >nul
reg add "HKLM\SOFTWARE\Microsoft\WindowsUpdate\UX\Settings" /v ActiveHoursEnd /t REG_DWORD /d 20 /f >nul

rem Niet opnieuw om aanmelding vragen na slaapstand (op netstroom)
powercfg /SETACVALUEINDEX SCHEME_CURRENT SUB_NONE CONSOLELOCK 0 >nul 2>&1
powercfg /SETACTIVE SCHEME_CURRENT >nul 2>&1

echo Er opent zo een venster "Gebruikersaccounts". Doe daarin:
echo   1. Klik op het account van deze tv (het account waarin Intermix TV is geinstalleerd).
echo   2. Haal het vinkje weg bij "Gebruikers moeten een gebruikersnaam en wachtwoord opgeven".
echo   3. Klik op OK en typ twee keer het wachtwoord van dat account.
echo.
echo Zie je dat vinkje niet? Start de pc opnieuw op en voer dit bestand nog een keer uit.
echo.
pause
netplwiz

echo.
echo Klaar. Bij de volgende herstart meldt deze pc zich vanzelf aan en start Intermix TV.
echo Terugdraaien: voer dit bestand opnieuw uit en zet het vinkje weer aan.
echo.
pause
