@echo off
rem UPSmart runs this before it shuts Windows down (Shutdown tab > Execute External Program).
set ROOT=D:\Game Dev\Dopamine Factory
set LOG=%ROOT%\chat-log\power-out.log
set SYS=%SystemRoot%\System32
if not exist "%ROOT%\chat-log" mkdir "%ROOT%\chat-log"
echo power out, shutdown started %DATE% %TIME%> "%ROOT%\chat-log\power-out.flag"
echo [%DATE% %TIME%] power out >> "%LOG%"
rem Blender sees the flag within 5 s and saves itself.
"%SYS%\tasklist.exe" /FI "IMAGENAME eq Unity.exe" | "%SYS%\find.exe" /I "Unity.exe" >nul
if not errorlevel 1 (
  "C:\Users\User\AppData\Local\Microsoft\WindowsApps\unity.exe" command --project-path "%ROOT%\GrandEngine" script eval --file "%ROOT%\tools\ups\SaveUnity.cs" >> "%LOG%" 2>&1
)
rem give Blender time to finish writing
"%SYS%\PING.EXE" -n 16 127.0.0.1 >nul
echo [%DATE% %TIME%] done >> "%LOG%"
