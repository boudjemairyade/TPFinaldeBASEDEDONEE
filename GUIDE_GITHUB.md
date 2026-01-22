# Guide : Mettre le Projet sur GitHub

## Étape 1 : Créer un Compte GitHub (si vous n'en avez pas)

1. Allez sur [github.com](https://github.com)
2. Cliquez sur "Sign up"
3. Créez votre compte

## Étape 2 : Créer un Nouveau Dépôt sur GitHub

1. Connectez-vous à GitHub
2. Cliquez sur le bouton "+" en haut à droite
3. Sélectionnez "New repository"
4. Remplissez les informations :
   - **Repository name** : `Livrestp3` (ou un nom de votre choix)
   - **Description** : "Application de gestion de bibliothèque - TP#3"
   - **Visibility** : Public ou Private (selon vos préférences)
   - **NE PAS** cocher "Initialize this repository with a README" (on a déjà un README)
5. Cliquez sur "Create repository"

## Étape 3 : Initialiser Git dans votre Projet (si pas déjà fait)

Ouvrez PowerShell dans le dossier du projet et exécutez :

```powershell
cd "c:\Users\Administrator\OneDrive\Desktop\Livrestp3"
git init
```

## Étape 4 : Ajouter les Fichiers

```powershell
git add .
```

Cela ajoute tous les fichiers au staging area (sauf ceux dans .gitignore).

## Étape 5 : Faire le Premier Commit

```powershell
git commit -m "Initial commit - Application de gestion de bibliothèque"
```

## Étape 6 : Connecter au Dépôt GitHub

Remplacez `VOTRE_NOM_UTILISATEUR` par votre nom d'utilisateur GitHub :

```powershell
git remote add origin https://github.com/VOTRE_NOM_UTILISATEUR/Livrestp3.git
```

Exemple : Si votre nom d'utilisateur est `jean123`, la commande sera :
```powershell
git remote add origin https://github.com/jean123/Livrestp3.git
```

## Étape 7 : Pousser le Code sur GitHub

```powershell
git branch -M main
git push -u origin main
```

Vous devrez entrer vos identifiants GitHub (nom d'utilisateur et mot de passe/token).

## Si vous avez des Erreurs

### Erreur : "remote origin already exists"

Si vous avez déjà un dépôt distant, supprimez-le d'abord :
```powershell
git remote remove origin
```
Puis refaites l'étape 6.

### Erreur : "Authentication failed"

GitHub n'accepte plus les mots de passe. Vous devez utiliser un **Personal Access Token** :

1. Allez sur GitHub → Settings → Developer settings → Personal access tokens → Tokens (classic)
2. Cliquez sur "Generate new token (classic)"
3. Donnez un nom au token (ex: "Livrestp3")
4. Cochez les permissions : `repo` (toutes les permissions du dépôt)
5. Cliquez sur "Generate token"
6. **Copiez le token** (vous ne pourrez plus le voir après)
7. Utilisez ce token comme mot de passe lors du `git push`

### Erreur : "failed to push some refs"

Si vous avez déjà des commits sur GitHub, vous devrez peut-être faire un pull d'abord :
```powershell
git pull origin main --allow-unrelated-histories
git push -u origin main
```

## Commandes Utiles pour Plus Tard

### Ajouter des Modifications

```powershell
git add .
git commit -m "Description de vos modifications"
git push
```

### Voir l'État

```powershell
git status
```

### Voir l'Historique

```powershell
git log
```

## Ajouter AntoineGrenier comme Collaborateur (Exigence du TP)

1. Allez sur votre dépôt GitHub
2. Cliquez sur "Settings" (en haut du dépôt)
3. Dans le menu de gauche, cliquez sur "Collaborators"
4. Cliquez sur "Add people"
5. Entrez le nom d'utilisateur GitHub d'AntoineGrenier
6. Cliquez sur "Add [nom] to this repository"

## Vérification

Après avoir poussé votre code, allez sur votre dépôt GitHub. Vous devriez voir tous vos fichiers, y compris :
- README.md
- Les dossiers BibliothequeApp.*
- La documentation
- Les scripts .bat

Votre projet est maintenant sur GitHub !
