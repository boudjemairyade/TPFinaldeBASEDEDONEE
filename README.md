# Application de Gestion de Bibliothèque

Application Windows Forms pour la gestion complète d'une bibliothèque avec Entity Framework Core et MySQL.

Projet : TP#3 - Institut Grasset  
Cours : 420-PA6-AG  
Session : Automne 2025

---

## Table des Matières

1. [Vue d'Ensemble](#vue-densemble)
2. [Fonctionnalités](#fonctionnalités)
3. [Architecture](#architecture)
4. [Technologies](#technologies)
5. [Installation et Configuration](#installation-et-configuration)
6. [Structure du Projet](#structure-du-projet)
7. [Base de Données](#base-de-données)
8. [Utilisation](#utilisation)
9. [Documentation](#documentation)
10. [Développement](#développement)

---

## Vue d'Ensemble

Cette application permet à une bibliothèque de gérer efficacement :
- Le catalogue de livres avec auteurs et catégories
- Les usagers et leurs informations
- Les emprunts de livres avec suivi des retours et pénalités
- Les activités (concours et événements) avec participations
- L'inventaire et l'emprunt de matériel
- Les rapports et statistiques

L'application respecte une architecture en couches avec le pattern Repository et utilise Entity Framework Core en mode Code First.

---

## Fonctionnalités

### Livres
- CRUD complet (Créer, Lire, Modifier, Supprimer)
- Recherche par titre ou auteur
- Gestion des exemplaires et disponibilité
- Association avec auteurs et catégories
- Évaluations par les usagers

### Usagers
- CRUD complet
- Gestion du statut (actif/inactif)
- Types d'usagers (Étudiant, Employé, Externe)
- Historique des emprunts

### Emprunts
- Enregistrement des emprunts
- Gestion des dates (emprunt, retour prévu, retour effectif)
- États : En cours, En retard, Retourné
- Calcul automatique des pénalités

### Activités
- Gestion des concours et événements
- Capacité maximale
- Gestion des participations
- Organisation par employé

### Matériel
- Gestion de l'inventaire (ordinateurs, projecteurs, etc.)
- Suivi de la disponibilité
- Historique d'emprunt

### Rapports
- Emprunts par usager
- Participations par activité
- Évaluations des livres (moyenne, distribution)

## Architecture

L'application suit une **architecture en couches** avec séparation claire des responsabilités :

```

### Couches

- **Domain** (`BibliothequeApp.Domain`) : Entités du domaine métier (Livre, Usager, Emprunt, etc.)
- **Data** (`BibliothequeApp.Data`) : Accès aux données via Entity Framework Core et pattern Repository
- **Business** (`BibliothequeApp.Business`) : Services métier et logique applicative
- **Presentation** (`BibliothequeApp.Presentation`) : Interface utilisateur Windows Forms

### Patterns Utilisés

- **Repository Pattern** : Abstraction de l'accès aux données
- **Dependency Injection** : Gestion des dépendances via Microsoft.Extensions.DependencyInjection
- **Code First** : Modèle de développement basé sur les entités

Pour plus de détails, consultez [DOCUMENTATION_TECHNIQUE.md](DOCUMENTATION_TECHNIQUE.md).

## Technologies

### Backend
- **.NET 8.0** : Framework de développement
- **C#** : Langage de programmation
- **Entity Framework Core 8.0** : ORM pour l'accès aux données
- **Pomelo.EntityFrameworkCore.MySql** : Provider MySQL pour EF Core
- **Microsoft.Extensions.DependencyInjection** : Injection de dépendances

### Base de Données
- **MySQL 8.0** : Système de gestion de base de données relationnelle
- **MySQL Workbench 8.0** : Outil de gestion et administration

### Interface Utilisateur
- **Windows Forms** : Framework d'interface graphique pour .NET

### Outils de Développement
- **Git** : Contrôle de version (obligatoire)
- **Entity Framework Core Tools** : Migrations et génération de code
- **Visual Studio / Visual Studio Code** : IDE de développement

## Installation et Configuration

### Prérequis

- .NET 8.0 SDK installé
- MySQL Server 8.0 installé et démarré
- MySQL Workbench 8.0 installé (recommandé)
- Git installé

### Étapes d'Installation

#### 1. Cloner le Dépôt

```bash
git clone <url-du-depot>
cd Livrestp3
```

#### 2. Installer les Outils Entity Framework Core

```bash
dotnet tool install --global dotnet-ef
```

#### 3. Restaurer les Packages NuGet

```bash
dotnet restore
```

#### 4. Créer la Base de Données

**Option A : Via MySQL Workbench (Recommandé)**

1. Ouvrez MySQL Workbench
2. Connectez-vous à votre serveur MySQL
3. Ouvrez un onglet SQL (Ctrl+Shift+Enter)
4. Exécutez le script `create_database.sql` ou copiez-collez :
   ```sql
   CREATE DATABASE IF NOT EXISTS BibliothequeDB 
   CHARACTER SET utf8mb4 
   COLLATE utf8mb4_unicode_ci;
   ```

Option B : Via Script Automatique

Double-cliquez sur `CREER_BASE.bat` pour ouvrir le script SQL dans le Bloc-notes, puis suivez les instructions.

#### 5. Configurer la Chaîne de Connexion

Ouvrez `BibliothequeApp.Presentation\Program.cs` et modifiez la ligne 31 si nécessaire :

```csharp
var connectionString = "Server=localhost;Port=3306;Database=BibliothequeDB;User=root;Password=;";
```

Important :
- Si vous avez un mot de passe MySQL : `Password=VOTRE_MOT_DE_PASSE;`
- Si le port est différent : `Port=3306;`
- Si l'utilisateur est différent : `User=nom_utilisateur;`

#### 6. Créer les Tables

**Option A : Via Script Automatique (Recommandé)**

Double-cliquez sur `CREER_TABLES.bat` à la racine du projet.

Option B : Via Commandes Manuelles

```bash
cd BibliothequeApp.Data
dotnet ef migrations add InitialCreate --startup-project ../BibliothequeApp.Presentation
dotnet ef database update --startup-project ../BibliothequeApp.Presentation
```

#### 7. Lancer l'Application

```bash
dotnet run --project BibliothequeApp.Presentation
```

### Vérification

Dans MySQL Workbench, vérifiez que :
- La base de données `BibliothequeDB` existe
- Les tables sont créées (Auteurs, Livres, Usagers, Emprunts, etc.)

Pour plus de détails, consultez [GUIDE_MYSQL_WORKBENCH.md](GUIDE_MYSQL_WORKBENCH.md).

## Structure du Projet

---

## Base de Données

### Entités Principales

| Entité | Description | Attributs Clés |

| **Livre** | Œuvre référencée par auteurs et catégories | Titre, ISBN, QuantiteExemplaires, DatePublication |
| **Usager** | Personne inscrite à la bibliothèque | Nom, Prenom, Email, EstActif, TypeUsagerId |
| **Emprunt** | Prêt d'un livre à un usager | DateEmprunt, DateRetourPrevue, DateRetourEffective, Penalite |
| **Activite** | Concours ou événement organisé | Titre, Type, DateActivite, CapaciteMax, EmployeId |
| **Materiel** | Ressources empruntables | Nom, Type, NumeroSerie, EstDisponible, Etat |
| **Evaluation** | Note et commentaire d'un usager | Note (1-5), Commentaire, DateEvaluation |
| **Employe** | Personnel de la bibliothèque | Nom, Prenom, Email, RoleEmployeId |
| **Auteur** | Auteur de livres | Nom, Prenom, DateNaissance, Nationalite |
| **Categorie** | Catégorie de livres | Nom, Description |

### Relations Principales

- **Livre ↔ Auteur** : Relation N-N (via table LivreAuteur)
- **Livre ↔ Categorie** : Relation N-N (via table LivreCategorie)
- **Usager → Emprunt** : Relation 1-N (un usager a plusieurs emprunts)
- **Livre → Emprunt** : Relation 1-N (un livre peut être emprunté plusieurs fois)
- **Usager ↔ Activite** : Relation N-N (via table Participation)
- **Usager ↔ Materiel** : Relation N-N (via table EmpruntMateriel)
- **Usager ↔ Livre** : Relation N-N (via table Evaluation)
- **Employe → Activite** : Relation 1-N (un employé organise plusieurs activités)

### Contraintes d'Intégrité

- **Cascade Delete** : Toutes les relations utilisent `ON DELETE RESTRICT` pour préserver l'historique
- **Contraintes Uniques** : Email (Usagers, Employes), Nom (Categories, TypeUsagers, RoleEmployes)
- **Contraintes de Vérification** : Note (1-5) pour les évaluations

Pour plus de détails, consultez [DOCUMENTATION_TECHNIQUE.md](DOCUMENTATION_TECHNIQUE.md).

## Utilisation

### Démarrage

1. Lancez l'application : `dotnet run --project BibliothequeApp.Presentation`
2. Le formulaire principal s'affiche avec les différents modules disponibles

### Modules Disponibles

#### 1. Livres
Accès : Bouton "Livres"
Fonctionnalités : CRUD complet, recherche par titre ou auteur, gestion des exemplaires. Association avec auteurs et catégories, affichage des évaluations.

#### 2. Usagers
Accès : Bouton "Usagers"
Fonctionnalités : CRUD complet, gestion du statut actif/inactif, recherche. Types d'usagers (Étudiant, Employé, Externe), historique des emprunts.

#### 3. Emprunts
Accès : Bouton "Emprunts"
Fonctionnalités : Enregistrement d'emprunts, retour de livres, calcul automatique des pénalités. États : En cours, En retard, Retourné. Pénalité de 2,50$ par jour de retard calculée au retour.

#### 4. Activités
Accès : Bouton "Activités"
Fonctionnalités : CRUD complet, gestion des participations, vérification de la capacité. Types : Concours ou Événement. Organisé par un employé avec capacité maximale.

#### 5. Matériel
Accès : Bouton "Matériel"
Fonctionnalités : CRUD complet, gestion de la disponibilité, historique d'emprunt. Types : Ordinateur portable, Projecteur, Tablette, etc.

#### 6. Rapports
Accès : Bouton "Rapports"
Onglets disponibles :
  - Emprunts par Usager : Liste des emprunts d'un usager avec états
  - Participations : Liste des participations à une activité
  - Évaluations : Évaluations d'un livre avec moyenne et commentaires

### Notes Importantes

- Suppression d'usager : L'historique d'emprunts est préservé (cascade delete désactivé)
- Pénalités : Calculées automatiquement lors du retour effectif (2,50$ par jour de retard)
- Disponibilité : Calculée en temps réel selon les emprunts en cours
- Capacité activités : Vérification automatique avant ajout de participation

Pour plus de détails, consultez [GUIDE_UTILISATEUR.md](GUIDE_UTILISATEUR.md).

## Documentation

### Documentation Disponible

- **[DOCUMENTATION_TECHNIQUE.md](DOCUMENTATION_TECHNIQUE.md)** : Documentation technique complète
  - Architecture détaillée
  - Schémas entités/associations (E/A)
  - Schéma relationnel
  - Dictionnaire de données
  - Technologies utilisées

- **[PLANIFICATION.md](PLANIFICATION.md)** : Plan de travail du projet
  - Tableau de tâches détaillé
  - Jalons et phases
  - Diagramme de Gantt simplifié
  - Répartition des responsabilités

- **[GUIDE_UTILISATEUR.md](GUIDE_UTILISATEUR.md)** : Guide d'utilisation de l'application
  - Instructions pour chaque module
  - Conseils d'utilisation
  - Problèmes courants et solutions

- **[GUIDE_MYSQL_WORKBENCH.md](GUIDE_MYSQL_WORKBENCH.md)** : Guide MySQL Workbench
  - Connexion au serveur
  - Création de la base de données
  - Vérification des tables
  - Dépannage

- **[GUIDE_GITHUB.md](GUIDE_GITHUB.md)** : Guide pour mettre le projet sur GitHub
  - Création d'un dépôt
  - Commandes Git essentielles
  - Ajout de collaborateurs

---

## Développement

### Migrations Entity Framework

#### Créer une Nouvelle Migration

```bash
cd BibliothequeApp.Data
dotnet ef migrations add NomMigration --startup-project ../BibliothequeApp.Presentation
```

#### Appliquer les Migrations

```bash
dotnet ef database update --startup-project ../BibliothequeApp.Presentation
```

#### Supprimer la Dernière Migration (si non appliquée)

```bash
dotnet ef migrations remove --startup-project ../BibliothequeApp.Presentation
```

### Structure du Code

- **Entités** : `BibliothequeApp.Domain/Entities/`
- **Repositories** : `BibliothequeApp.Data/Repositories/`
- **Services** : `BibliothequeApp.Business/Services/`
- **Formulaires** : `BibliothequeApp.Presentation/`

### Bonnes Pratiques

1. Git : commits réguliers avec messages clairs
2. Migrations : ne jamais modifier une migration appliquée, créer une nouvelle
3. Cascade Delete : toujours utiliser RESTRICT pour préserver l'historique
4. Validation : valider les données au niveau Business Layer
5. Documentation : mettre à jour la documentation au fur et à mesure

---

## Contribution

### Collaborateurs

Ajouter AntoineGrenier comme collaborateur sur Git (exigence du TP).

### Workflow Git

1. Créer une branche pour chaque fonctionnalité
2. Commits réguliers avec messages descriptifs
3. Merge dans la branche principale après validation

---

## Support et Contact

Pour toute question ou problème :
1. Consultez la documentation technique
2. Vérifiez le guide utilisateur
3. Consultez les guides MySQL Workbench

---

## Licence

Ce projet est développé dans le cadre du TP#3 - Institut Grasset (420-PA6-AG).

---

Version : 1.0  
Date : Automne 2025

#   T P F i n a l d e B A S E D E D O N E E 
 
 #   T P F i n a l d e B A S E D E D O N E E 
 
 