@echo off
echo ========================================
echo   CREATION DE LA BASE DE DONNEES MySQL
echo ========================================
echo.
echo Ce script va ouvrir le fichier SQL dans le Bloc-notes
echo pour que vous puissiez le copier facilement.
echo.
pause
echo.
echo Ouverture du fichier SQL...
start notepad "%~dp0script_simple.sql"
echo.
echo ========================================
echo   INSTRUCTIONS :
echo ========================================
echo 1. Le fichier SQL est maintenant ouvert dans le Bloc-notes
echo 2. Copiez TOUT le contenu (Ctrl+A puis Ctrl+C)
echo 3. Ouvrez MySQL Workbench
echo 4. Connectez-vous a votre serveur MySQL
echo 5. Cliquez sur l'icone SQL (ou Ctrl+Shift+Enter)
echo 6. Collez le code (Ctrl+V)
echo 7. Cliquez sur Execute (icone eclair) ou Ctrl+Enter
echo.
echo ========================================
pause
