@echo off
cd /d "%~dp0"
call npm.cmd start -- --go
pause

