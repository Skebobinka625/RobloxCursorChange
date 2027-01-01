@echo off
setlocal
cd /d "%~dp0"
set "CSC=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" set "CSC=%SystemRoot%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
if not exist bin mkdir bin
"%CSC%" /nologo /target:winexe /optimize+ /out:bin\RobloxCursorChange.exe RobloxCursorChange.cs
exit /b %errorlevel%
