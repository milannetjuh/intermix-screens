@echo off
rem Bouwt IntermixTV.exe met de C#-compiler die standaard in Windows zit.
cd /d "%~dp0"
rem Het programma komt in bin\ (het oude pad tv\IntermixTV.exe kan door de virusscanner geblokkeerd zijn)
if not exist bin mkdir bin
"%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /optimize+ /out:bin\IntermixTV.exe /r:System.Management.dll /r:Microsoft.CSharp.dll /r:System.Core.dll /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.Web.Extensions.dll IntermixTV.cs Instellingen.cs Editor.cs Update.cs Bediening.cs Web.cs Beheer.cs Scherm.cs Knoppen.cs Status.cs Vergadering.cs
if errorlevel 1 (echo Bouwen mislukt & exit /b 1)
echo bin\IntermixTV.exe gebouwd.
