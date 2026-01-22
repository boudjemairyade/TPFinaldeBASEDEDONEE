# Guide Complet : MySQL Workbench 8.0

Votre projet est configuré pour MySQL Workbench 8.0.

## Étape 1 : Ouvrir MySQL Workbench

1. Double-cliquez sur **MySQL Workbench** sur votre bureau
2. Vous verrez l'écran d'accueil avec vos connexions

## Étape 2 : Se connecter au serveur MySQL

1. Dans la liste des connexions, double-cliquez sur votre connexion
   - Généralement nommée `localhost` ou `root@localhost`
   - Ou créez une nouvelle connexion si nécessaire

2. **Si vous créez une nouvelle connexion :**
   - Cliquez sur le bouton **"+"** à côté de "MySQL Connections"
   - **Connection Name** : `BibliothequeDB` (ou un nom de votre choix)
   - **Hostname** : `localhost` ou `127.0.0.1`
   - **Port** : `3306` (port par défaut de MySQL)
   - **Username** : `root` (ou votre utilisateur MySQL)
   - **Password** : Cliquez sur "Store in Keychain" et entrez votre mot de passe
   - Cliquez sur **"Test Connection"** pour vérifier
   - Cliquez sur **"OK"** puis double-cliquez sur la nouvelle connexion

3. Entrez votre mot de passe MySQL si demandé
4. Cliquez sur **"OK"**

## Étape 3 : Créer la base de données

### Méthode A : Via le script SQL (Recommandé)

1. Dans MySQL Workbench, une fois connecté, cliquez sur l'icône **"SQL"** en haut
   - Ou appuyez sur `Ctrl+Shift+Enter`
   - Un nouvel onglet SQL s'ouvre

2. Ouvrez le fichier `create_database.sql` :
   - **File → Open SQL Script...**
   - Naviguez vers : `c:\Users\Administrator\OneDrive\Desktop\Livrestp3\`
   - Sélectionnez `create_database.sql` ou `script_simple.sql`
   - Cliquez sur **"Open"**

3. Exécutez le script :
   - Cliquez sur l'icône Execute (ou appuyez sur `Ctrl+Enter`)
   - Vous devriez voir "1 row(s) affected" en bas

### Méthode B : Copier-coller directement

1. Cliquez sur l'icône **"SQL"** (ou `Ctrl+Shift+Enter`)
2. Copiez et collez ce code :

```sql
CREATE DATABASE IF NOT EXISTS BibliothequeDB 
CHARACTER SET utf8mb4 
COLLATE utf8mb4_unicode_ci;
```

3. Cliquez sur Execute (ou `Ctrl+Enter`)

## Étape 4 : Vérifier que la base de données existe

Dans le même onglet SQL, exécutez :

```sql
SHOW DATABASES;
```

Vous devriez voir BibliothequeDB dans la liste.

## Étape 5 : Créer les tables avec Entity Framework

Ouvrez PowerShell dans le dossier du projet et exécutez :

```powershell
# 1. Restaurer les packages NuGet
dotnet restore

# 2. Aller dans le dossier Data
cd BibliothequeApp.Data

# 3. Créer la migration
dotnet ef migrations add InitialCreate --startup-project ../BibliothequeApp.Presentation

# 4. Appliquer la migration (créer les tables)
dotnet ef database update --startup-project ../BibliothequeApp.Presentation
```

## Étape 6 : Vérifier les tables dans MySQL Workbench

1. Dans MySQL Workbench, dans le panneau de gauche (**Navigator**)
2. Cliquez sur l'icône de rafraîchissement à côté de "SCHEMAS"
3. Développez **BibliothequeDB** → **Tables**
4. Vous devriez voir toutes les tables créées : `Auteurs`, `Livres`, `Usagers`, `Emprunts`, etc.

## Problèmes Courants

### Erreur : "Access denied for user 'root'@'localhost'"

Solution :
1. Vérifiez votre mot de passe MySQL
2. Modifiez la chaîne de connexion dans `Program.cs` ligne 31 :
   ```csharp
   var connectionString = "Server=localhost;Port=3306;Database=BibliothequeDB;User=root;Password=VOTRE_MOT_DE_PASSE;";
   ```

### Erreur : "Can't connect to MySQL server"

Solutions :
1. Vérifiez que MySQL Server est démarré :
   - Ouvrez Services (Win+R → services.msc)
   - Cherchez MySQL80 ou MySQL
   - Assurez-vous qu'il est démarré

2. Vérifiez le port :
   - Le port par défaut est `3306`
   - Si différent, modifiez dans `Program.cs` : `Port=3306`

### Erreur : "Unknown database 'BibliothequeDB'"

**Solution :** La base de données n'existe pas. Suivez l'Étape 3 pour la créer.

### Erreur lors de `dotnet ef migrations add`

**Solution :** Installez les outils EF Core :
```powershell
dotnet tool install --global dotnet-ef
```

## Configuration de la Chaîne de Connexion

Le fichier `Program.cs` contient actuellement :
```csharp
Server=localhost;Port=3306;Database=BibliothequeDB;User=root;Password=;
```

Si vous avez un mot de passe MySQL, modifiez Password=; par Password=VOTRE_MOT_DE_PASSE;

Exemple :
```csharp
var connectionString = "Server=localhost;Port=3306;Database=BibliothequeDB;User=root;Password=monMotDePasse123;";
```

## Interface MySQL Workbench

- Navigator (gauche) : Affiche vos bases de données et tables
- SQL Editor (centre) : Pour écrire et exécuter des requêtes SQL
- Output (bas) : Affiche les résultats et messages

## Commandes SQL Utiles

```sql
-- Voir toutes les bases de données
SHOW DATABASES;

-- Utiliser une base de données
USE BibliothequeDB;

-- Voir toutes les tables
SHOW TABLES;

-- Voir la structure d'une table
DESCRIBE NomTable;

-- Voir le contenu d'une table
SELECT * FROM NomTable;
```

---

C'est tout ! Votre application est maintenant prête à utiliser MySQL Workbench 8.0.
