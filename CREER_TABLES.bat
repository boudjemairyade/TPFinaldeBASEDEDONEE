@echo off
echo ========================================
echo   CREATION DES TABLES DANS LA BASE DE DONNEES
echo ========================================
echo.
echo Cette operation va creer toutes les tables necessaires.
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
echo Etape 2: Creation de la migration...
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
echo Etape 3: Application de la migration (creation des tables)...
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
echo Vous pouvez maintenant lancer l'application!
pause
