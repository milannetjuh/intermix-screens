@echo off
rem Haalt IntermixTV weg van deze pc.
taskkill /im IntermixTV.exe /f >nul 2>&1
del "%APPDATA%\Microsoft\Windows\Start Menu\Programs\Startup\IntermixTV.lnk" >nul 2>&1
rmdir /s /q "%USERPROFILE%\IntermixTV" >nul 2>&1
echo IntermixTV is verwijderd.
pause
