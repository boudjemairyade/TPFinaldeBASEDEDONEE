@echo off
echo ========================================
echo   CREATION DES TABLES ET REMPLISSAGE
echo ========================================
echo.
echo Cette operation va:
echo 1. Creer toutes les tables dans la base de donnees
echo 2. Remplir la base avec des donnees de test
echo.
pause
echo.
echo ========================================
echo   ETAPE 1: CREATION DES TABLES
echo ========================================
echo.
echo Etape 1.1: Restauration des packages NuGet...
cd /d "%~dp0"
call dotnet restore
if errorlevel 1 (
    echo ERREUR: Echec de la restauration des packages
    pause
    exit /b 1
)
echo.
echo Etape 1.2: Creation de la migration...
cd BibliothequeApp.Data
call dotnet ef migrations add InitialCreate --startup-project ../BibliothequeApp.Presentation
if errorlevel 1 (
    echo ERREUR: Echec de la creation de la migration
    echo.
    echo Verifiez que vous avez installe les outils EF Core:
    echo dotnet tool install --global dotnet-ef
    pause
    exit /b 1
)
echo.
echo Etape 1.3: Application de la migration (creation des tables)...
call dotnet ef database update --startup-project ../BibliothequeApp.Presentation
if errorlevel 1 (
    echo ERREUR: Echec de la creation des tables
    pause
    exit /b 1
)
echo.
echo ========================================
echo   SUCCES! Les tables ont ete creees.
echo ========================================
echo.
pause
echo.
echo ========================================
echo   ETAPE 2: REMPLISSAGE DE LA BASE
echo ========================================
echo.
cd /d "%~dp0"
echo Etape 2.1: Compilation du projet...
call dotnet build
if errorlevel 1 (
    echo ERREUR: Echec de la compilation
    pause
    exit /b 1
)
echo.
echo Etape 2.2: Remplissage de la base de donnees...
call dotnet run --project BibliothequeApp.Presentation -- --seed
if errorlevel 1 (
    echo ERREUR: Echec du remplissage de la base de donnees
    pause
    exit /b 1
)
echo.
echo ========================================
echo   SUCCES! La base de donnees est prete!
echo ========================================
echo.
echo Vous pouvez maintenant lancer l'application avec:
echo dotnet run --project BibliothequeApp.Presentation
echo.
pause
