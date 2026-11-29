@echo off
chcp 65001 >nul
title Publicar Cloud Sprint - Git Credential Manager
set "PUBLICADOR=%~dp0Publicar_Cloud_Sprint_MFA.exe"
if not exist "%PUBLICADOR%" set "PUBLICADOR=%~dp0..\..\output\launcher\Publicar_Cloud_Sprint_MFA.exe"
if not exist "%PUBLICADOR%" goto :ausente
"%PUBLICADOR%"
exit /b %errorlevel%
:ausente
echo Extraia todos os arquivos do ZIP e abra novamente Publicar_GitHub.cmd.
echo O executavel Publicar_Cloud_Sprint_MFA.exe precisa estar na mesma pasta.
pause
exit /b 1
