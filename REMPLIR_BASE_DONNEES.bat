@echo off
echo ========================================
echo   REMPLISSAGE DE LA BASE DE DONNEES
echo ========================================
echo.
echo Cette operation va remplir la base de donnees avec des donnees de test.
echo.
echo ATTENTION: Assurez-vous que les tables ont ete creees avant d'executer ce script!
echo.
pause
echo.
echo Etape 1: Restauration des packages NuGet...
cd /d "%~dp0"
call dotnet restore
if errorlevel 1 (
    echo ERREUR: Echec de la restauration des packages
    pause
    exit /b 1
)
echo.
echo Etape 2: Compilation du projet...
call dotnet build
if errorlevel 1 (
    echo ERREUR: Echec de la compilation
    pause
    exit /b 1
)
echo.
echo Etape 3: Execution du script de remplissage...
call dotnet run --project BibliothequeApp.Presentation -- --seed
if errorlevel 1 (
    echo ERREUR: Echec du remplissage de la base de donnees
    pause
    exit /b 1
)
echo.
echo ========================================
echo   SUCCES! La base de donnees a ete remplie.
echo ========================================
echo.
pause
