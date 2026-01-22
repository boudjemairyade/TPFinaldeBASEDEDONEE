# Guide Utilisateur - Application de Gestion de Bibliothèque

## Introduction

Cette application permet de gérer efficacement une bibliothèque avec toutes les fonctionnalités essentielles : gestion des livres, usagers, emprunts, activités, matériel et rapports.

## Démarrage

1. Lancez l'application
2. Le formulaire principal s'affiche avec les différents modules disponibles

## Modules

### 1. Gestion des Livres

Accès : Cliquez sur le bouton "Livres"

Fonctionnalités :
- Ajouter : Créer un nouveau livre avec titre, ISBN, quantité d'exemplaires, date de publication
- Modifier : Modifier les informations d'un livre existant
- Supprimer : Supprimer un livre (attention : vérifiez qu'il n'y a pas d'emprunts en cours)
- Rechercher : Rechercher un livre par titre ou auteur

Informations affichées : Titre, ISBN, quantité totale, exemplaires disponibles, liste des auteurs, catégories.

### 2. Gestion des Usagers

Accès : Cliquez sur le bouton "Usagers"

Fonctionnalités :
- Ajouter : Enregistrer un nouvel usager avec ses coordonnées
- Modifier : Modifier les informations d'un usager
- Supprimer : Supprimer un usager (l'historique d'emprunts est conservé)
- Rechercher : Rechercher un usager par nom ou prénom
- Statut : Activer ou désactiver un usager

Champs obligatoires : Nom, Prénom, Email

### 3. Gestion des Emprunts

Accès : Cliquez sur le bouton "Emprunts"

Fonctionnalités :
- Nouvel Emprunt : Enregistrer un emprunt (usager, livre, date de retour prévue)
- Retourner : Marquer un emprunt comme retourné (pénalité calculée automatiquement si en retard)

États des emprunts :
- En cours : Emprunt non retourné et date de retour non dépassée
- En retard : Emprunt non retourné et date de retour dépassée
- Retourné : Emprunt retourné

Pénalités : Calculées automatiquement à 2,50$ par jour de retard, appliquées uniquement lors du retour effectif.

### 4. Gestion des Activités

**Accès** : Cliquez sur le bouton "Activités"

**Fonctionnalités** :
- **Ajouter** : Créer une nouvelle activité (concours ou événement)
- **Modifier** : Modifier les informations d'une activité
- **Supprimer** : Supprimer une activité

**Types d'activités** :
- Concours
- Événement

**Informations requises** :
- Titre
- Type
- Date de l'activité
- Capacité maximale
- Organisateur (employé)

### 5. Gestion du Matériel

Accès : Cliquez sur le bouton "Matériel"

Fonctionnalités :
- Ajouter : Enregistrer un nouveau matériel (ordinateur, projecteur, etc.)
- Modifier : Modifier les informations d'un matériel
- Supprimer : Supprimer un matériel

Types de matériel : Ordinateur portable, Projecteur, Tablette, Autre

Informations : Nom, type, numéro de série, état (bon, moyen, à réparer, etc.), disponibilité

### 6. Rapports

Accès : Cliquez sur le bouton "Rapports"

Onglets disponibles :

#### Emprunts par Usager
Sélectionnez un usager dans la liste déroulante. Affiche tous les emprunts de cet usager avec leurs états. Si l'usager n'a aucun emprunt, un message indique "Pour aujourd'hui, c'est calme...".

#### Participations
Sélectionnez une activité dans la liste déroulante. Affiche toutes les participations avec présence/absence. Si aucune participation, un message indique "Pour aujourd'hui, c'est calme...".

#### Évaluations
Sélectionnez un livre dans la liste déroulante. Affiche toutes les évaluations avec notes et commentaires, ainsi que la moyenne des notes. Si aucune évaluation, un message indique "Pour aujourd'hui, c'est calme...".

## Conseils d'Utilisation

1. **Avant de supprimer** : Vérifiez toujours qu'il n'y a pas de dépendances (emprunts en cours, participations, etc.)

2. **Gestion des emprunts** : 
   - Vérifiez la disponibilité avant d'enregistrer un emprunt
   - Retournez les emprunts rapidement pour éviter les pénalités

3. **Recherche** : Utilisez la fonction de recherche pour trouver rapidement des éléments

4. **Statut des usagers** : Désactivez plutôt que supprimer pour conserver l'historique

5. **Activités** : Vérifiez la capacité maximale avant d'ajouter des participations

## Problèmes Courants

Erreur "Aucun exemplaire disponible" : Le livre est actuellement emprunté par d'autres usagers. Attendez qu'un exemplaire soit retourné.

Erreur "Capacité maximale atteinte" : L'activité a atteint son nombre maximum de participants. Créez une nouvelle session ou augmentez la capacité.

Pénalité non calculée : Les pénalités ne sont calculées qu'au moment du retour effectif. Vérifiez que la date de retour effective est renseignée.

## Support

Pour toute question ou problème, consultez le fichier README.md pour les détails techniques.

