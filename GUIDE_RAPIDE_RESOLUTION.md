# Guide Rapide - Résolution du Problème "Table doesn't exist"

## Problème

**Erreur** : `'Table 'bibliothequedb.livres' doesn't exist'`

Cette erreur signifie que les tables n'ont pas encore été créées dans la base de données MySQL.

## Solution : Créer les Tables et Remplir la Base

### Option 1 : Script Automatique (Recommandé)

Double-cliquez sur `CREER_ET_REMPLIR.bat`

Ce script va automatiquement :
1. Créer toutes les tables dans la base de données
2. Remplir la base avec des données de test

C'est la méthode la plus simple.

---

### Option 2 : Étapes Séparées

#### Étape 1 : Créer les Tables

**Double-cliquez sur** : `CREER_TABLES.bat`

Ou exécutez manuellement dans PowerShell :

```powershell
cd BibliothequeApp.Data
dotnet ef migrations add InitialCreate --startup-project ../BibliothequeApp.Presentation
dotnet ef database update --startup-project ../BibliothequeApp.Presentation
```

#### Étape 2 : Remplir la Base de Données

**Double-cliquez sur** : `REMPLIR_BASE_DONNEES.bat`

Ou exécutez manuellement :

```powershell
dotnet run --project BibliothequeApp.Presentation -- --seed
```

---

## Vérification dans MySQL Workbench

Après avoir créé les tables :

1. Ouvrez MySQL Workbench
2. Connectez-vous à votre serveur
3. Rafraîchissez le schéma `BibliothequeDB` (clic droit → Refresh All)
4. Développez `BibliothequeDB` → `Tables`
5. Vous devriez voir toutes les tables créées

---

## Données de Test Incluses

Le script de remplissage crée :

- 3 types d'usagers : Étudiant, Employé, Externe
- 3 rôles d'employés : Bibliothécaire, Administrateur, Technicien
- 2 employés : Marie Dupont, Jean Martin
- 4 catégories : Roman, Sciences, Histoire, Informatique
- 4 auteurs : Michel Tremblay, Isabel Garcia, John Smith, Sophie Dubois
- 4 livres : Le Code Secret, Histoire du Québec, Introduction à C#, Les Aventures de l'Esprit
- 3 usagers : Pierre Lavoie, Julie Bernard, Marc Roy
- 3 emprunts avec différents états (en cours, retourné, en retard avec pénalité)
- 2 activités : Concours de Lecture, Conférence sur l'Histoire
- 3 participations aux activités
- 3 matériels : Ordinateur portable, Projecteur, Tablette iPad
- 2 emprunts de matériel
- 3 évaluations avec notes et commentaires sur les livres
- 1 réservation de livre

---

## Après le Remplissage

Vous pouvez maintenant lancer l'application :

```powershell
dotnet run --project BibliothequeApp.Presentation
```

L'application devrait fonctionner sans erreur.

---

## Problèmes Courants

### Erreur : "dotnet-ef command not found"

**Solution** : Installez les outils EF Core :

```powershell
dotnet tool install --global dotnet-ef
```

### Erreur : "Can't connect to MySQL server"

**Solutions** :
1. Vérifiez que MySQL Server est démarré
2. Vérifiez la chaîne de connexion dans `Program.cs` (ligne 31)
3. Vérifiez que la base de données `BibliothequeDB` existe

### Erreur : "Access denied for user 'root'@'localhost'"

**Solution** : Modifiez le mot de passe dans `Program.cs` :

```csharp
var connectionString = "Server=localhost;Port=3306;Database=BibliothequeDB;User=root;Password=VOTRE_MOT_DE_PASSE;";
```

---

## Fichiers Disponibles

- **CREER_ET_REMPLIR.bat** : Crée les tables ET remplit la base (tout-en-un)
- **CREER_TABLES.bat** : Crée uniquement les tables
- **REMPLIR_BASE_DONNEES.bat** : Remplit uniquement la base (tables doivent exister)

---

Bon développement !
