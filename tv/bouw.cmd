@echo off
rem Bouwt IntermixTV.exe met de C#-compiler die standaard in Windows zit.
cd /d "%~dp0"
"%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /optimize+ /out:IntermixTV.exe /r:System.Management.dll /r:Microsoft.CSharp.dll /r:System.Core.dll IntermixTV.cs
if errorlevel 1 (echo Bouwen mislukt & exit /b 1)
echo IntermixTV.exe gebouwd.
