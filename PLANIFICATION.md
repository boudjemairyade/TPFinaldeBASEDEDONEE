# Planification du Projet - Application de Gestion de Bibliothèque

## Vue d'Ensemble

**Projet** : Application de Gestion de Bibliothèque  
**Technologies** : .NET 8.0, C#, Entity Framework Core, MySQL, Windows Forms  
**Durée estimée** : 6-8 semaines  
**Méthodologie** : Développement itératif avec architecture en couches

---

## Jalons Principaux

### Jalon 1 : Modélisation et Conception (Semaine 1-2)
- Identification des besoins fonctionnels
- Modélisation entités/associations (E/A)
- Modélisation relationnelle
- Dictionnaire de données
- Architecture en couches

### Jalon 2 : Création de la Base de Données (Semaine 2-3)
- Configuration Entity Framework Core
- Création des entités Domain
- Configuration du DbContext
- Génération des migrations
- Application des migrations (création des tables)

### Jalon 3 : Développement des Couches (Semaine 3-5)
- Implémentation Data Layer (Repositories)
- Implémentation Business Layer (Services)
- Configuration de l'injection de dépendances

### Jalon 4 : Interface Utilisateur (Semaine 4-6)
- Formulaires de gestion (Livres, Usagers, Emprunts)
- Formulaires de gestion (Activités, Matériel)
- Formulaires de rapports
- Interface principale

### Jalon 5 : Tests et Validation (Semaine 6-7)
- Tests fonctionnels
- Validation des règles métier
- Correction des bugs

### Jalon 6 : Documentation (Semaine 7-8)
- Documentation technique
- Guide utilisateur
- README complet

---

## Tableau de Tâches Détaillé

### Phase 1 : Analyse et Conception

| Tâche | Description | Durée | Statut |

| 1.1 | Analyse des besoins fonctionnels | 2 jours | Terminé |
| 1.2 | Modélisation E/A (diagramme) | 2 jours | Terminé |
| 1.3 | Modélisation relationnelle (schéma) | 2 jours | Terminé |
| 1.4 | Dictionnaire de données | 1 jour | Terminé |
| 1.5 | Architecture en couches | 1 jour | Terminé |
| 1.6 | Planification du projet | 1 jour | Terminé |

**Total Phase 1** : ~9 jours

---

### Phase 2 : Configuration et Infrastructure

| Tâche | Description | Durée | Statut |

| 2.1 | Configuration du projet .NET | 0.5 jour | Terminé |
| 2.2 | Installation des packages NuGet | 0.5 jour | Terminé |
| 2.3 | Configuration MySQL et chaîne de connexion | 1 jour | Terminé |
| 2.4 | Création de la structure en couches | 1 jour | Terminé |
| 2.5 | Configuration de l'injection de dépendances | 1 jour | Terminé |

**Total Phase 2** : ~4 jours

---

### Phase 3 : Modèle de Données (Domain Layer)

| Tâche | Description | Durée | Statut |

| 3.1 | Création entité Livre | 0.5 jour | Terminé |
| 3.2 | Création entité Auteur | 0.5 jour | Terminé |
| 3.3 | Création entité Categorie | 0.5 jour | Terminé |
| 3.4 | Création entité Usager | 0.5 jour | Terminé |
| 3.5 | Création entité TypeUsager | 0.5 jour | Terminé |
| 3.6 | Création entité Emprunt | 0.5 jour | Terminé |
| 3.7 | Création entité Reservation | 0.5 jour | Terminé |
| 3.8 | Création entité Activite | 0.5 jour | Terminé |
| 3.9 | Création entité Participation | 0.5 jour | Terminé |
| 3.10 | Création entité Materiel | 0.5 jour | Terminé |
| 3.11 | Création entité EmpruntMateriel | 0.5 jour | Terminé |
| 3.12 | Création entité Employe | 0.5 jour | Terminé |
| 3.13 | Création entité RoleEmploye | 0.5 jour | Terminé |
| 3.14 | Création entité Evaluation | 0.5 jour | Terminé |
| 3.15 | Création tables de jonction (LivreAuteur, LivreCategorie) | 0.5 jour | Terminé |

**Total Phase 3** : ~7.5 jours

---

### Phase 4 : Accès aux Données (Data Layer)

| Tâche | Description | Durée | Statut |

| 4.1 | Création BibliothequeContext | 1 jour | Terminé |
| 4.2 | Configuration des relations EF Core | 2 jours | Terminé |
| 4.3 | Configuration cascade delete (RESTRICT) | 1 jour | Terminé |
| 4.4 | Implémentation IRepository<T> | 1 jour | Terminé |
| 4.5 | Implémentation Repository<T> | 1 jour | Terminé |
| 4.6 | Création ILivreRepository + LivreRepository | 1 jour | Terminé |
| 4.7 | Création IUsagerRepository + UsagerRepository | 1 jour | Terminé |
| 4.8 | Création IEmpruntRepository + EmpruntRepository | 1 jour | Terminé |
| 4.9 | Création IActiviteRepository + ActiviteRepository | 1 jour | Terminé |
| 4.10 | Création IParticipationRepository + ParticipationRepository | 1 jour | Terminé |
| 4.11 | Création IMaterielRepository + MaterielRepository | 1 jour | Terminé |
| 4.12 | Création IEvaluationRepository + EvaluationRepository | 1 jour | Terminé |
| 4.13 | Génération migration InitialCreate | 0.5 jour | Terminé |
| 4.14 | Application migration (création tables) | 0.5 jour | Terminé |

**Total Phase 4** : ~13 jours

---

### Phase 5 : Logique Métier (Business Layer)

| Tâche | Description | Durée | Statut |

| 5.1 | Création ILivreService + LivreService | 1.5 jours | Terminé |
| 5.2 | Création IUsagerService + UsagerService | 1.5 jours | Terminé |
| 5.3 | Création IEmpruntService + EmpruntService | 2 jours | Terminé |
| 5.4 | Création IActiviteService + ActiviteService | 1.5 jours | Terminé |
| 5.5 | Création IParticipationService + ParticipationService | 1 jour | Terminé |
| 5.6 | Création IMaterielService + MaterielService | 1.5 jours | Terminé |
| 5.7 | Création IEvaluationService + EvaluationService | 1 jour | Terminé |
| 5.8 | Implémentation règles métier (pénalités, disponibilité) | 2 jours | Terminé |
| 5.9 | Validation des données | 1 jour | Terminé |

**Total Phase 5** : ~13 jours

---

### Phase 6 : Interface Utilisateur (Presentation Layer)

| Tâche | Description | Durée | Statut |

| 6.1 | Création FormPrincipal | 1 jour | Terminé |
| 6.2 | Création FormLivres (liste + CRUD) | 2 jours | Terminé |
| 6.3 | Création FormLivreDetail | 1 jour | Terminé |
| 6.4 | Création FormUsagers (liste + CRUD) | 2 jours | Terminé |
| 6.5 | Création FormUsagerDetail | 1 jour | Terminé |
| 6.6 | Création FormEmprunts (liste + CRUD) | 2 jours | Terminé |
| 6.7 | Création FormEmpruntDetail | 1 jour | Terminé |
| 6.8 | Création FormActivites (liste + CRUD) | 2 jours | Terminé |
| 6.9 | Création FormActiviteDetail | 1 jour | Terminé |
| 6.10 | Création FormMateriel (liste + CRUD) | 2 jours | Terminé |
| 6.11 | Création FormMaterielDetail | 1 jour | Terminé |
| 6.12 | Création FormRapports (3 onglets) | 2 jours | Terminé |
| 6.13 | Intégration recherche/filtre | 1 jour | Terminé |
| 6.14 | Amélioration UX/UI | 1 jour | Terminé |

**Total Phase 6** : ~20 jours

---

### Phase 7 : Fonctionnalités Avancées

| Tâche | Description | Durée | Statut |

| 7.1 | Calcul automatique des pénalités | 1 jour | Terminé |
| 7.2 | Gestion des états d'emprunt | 0.5 jour | Terminé |
| 7.3 | Vérification disponibilité livres | 0.5 jour | Terminé |
| 7.4 | Vérification capacité activités | 0.5 jour | Terminé |
| 7.5 | Calcul moyenne évaluations | 0.5 jour | Terminé |
| 7.6 | Gestion statut usager (actif/inactif) | 0.5 jour | Terminé |

**Total Phase 7** : ~3.5 jours

---

### Phase 8 : Tests et Validation

| Tâche | Description | Durée | Statut |

| 8.1 | Tests CRUD Livres | 0.5 jour | En cours |
| 8.2 | Tests CRUD Usagers | 0.5 jour | En cours |
| 8.3 | Tests CRUD Emprunts | 0.5 jour | En cours |
| 8.4 | Tests CRUD Activités | 0.5 jour | En cours |
| 8.5 | Tests CRUD Matériel | 0.5 jour | En cours |
| 8.6 | Tests rapports | 0.5 jour | En cours |
| 8.7 | Tests règles métier | 1 jour | En cours |
| 8.8 | Tests intégrité référentielle | 0.5 jour | En cours |
| 8.9 | Correction bugs | 2 jours | En cours |

**Total Phase 8** : ~6.5 jours

---

### Phase 9 : Documentation

| Tâche | Description | Durée | Statut |

| 9.1 | Documentation technique complète | 2 jours | Terminé |
| 9.2 | Guide utilisateur | 1 jour | Terminé |
| 9.3 | README principal | 0.5 jour | En cours |
| 9.4 | Commentaires code | 1 jour | En cours |
| 9.5 | Schémas et diagrammes | 1 jour | Terminé |

**Total Phase 9** : ~5.5 jours

---

## Diagramme de Gantt Simplifié

```
Semaine 1-2:Modélisation et Conception
Semaine 2-3:  Base de données + Domain
Semaine 3-4:  Data Layer + Business Layer
Semaine 4-6: Interface Utilisateur
Semaine 6-7:  Tests et Validation
Semaine 7-8:  Documentation finale
```

---

## Répartition des Responsabilités (si travail en équipe)

### Développeur 1 : Backend
- Domain Layer (entités)
- Data Layer (repositories)
- Business Layer (services)
- Base de données

### Développeur 2 : Frontend
- Presentation Layer (Windows Forms)
- Interface utilisateur
- Intégration avec services

### Développeur 3 : Documentation et Tests
- Documentation technique
- Guide utilisateur
- Tests fonctionnels

---

## Risques et Contingences

| Risque | Probabilité | Impact | Mitigation |

| Problèmes de connexion MySQL | Moyenne | Élevé | Tests précoces, documentation claire |
| Complexité des relations N-N | Faible | Moyen | Utilisation de tables de jonction |
| Gestion cascade delete | Moyenne | Élevé | Configuration RESTRICT dès le début |
| Retards dans le développement | Moyenne | Moyen | Planification avec buffer, priorités |

---

## Critères de Succès

### Fonctionnels
- Tous les CRUD fonctionnent correctement
- Tous les rapports génèrent les bonnes données
- Règles métier respectées (pénalités, disponibilité, etc.)
- Intégrité référentielle préservée

### Techniques
- Architecture en couches respectée
- Pattern Repository implémenté
- Code First avec migrations
- Injection de dépendances configurée

### Qualité
- Code propre et commenté
- Documentation complète
- Interface utilisateur claire
- Gestion d'erreurs appropriée

---

## Livrables

### Code Source
- Projet .NET complet avec toutes les couches
- Migrations Entity Framework
- Scripts SQL de création de base

### Documentation
- Documentation technique (DOCUMENTATION_TECHNIQUE.md)
- Guide utilisateur (GUIDE_UTILISATEUR.md)
- README principal
- Planification (ce document)

### Base de Données
- Schéma relationnel implémenté
- Contraintes d'intégrité configurées
- Données de test (optionnel)

---

## Notes Importantes

1. **Git** : Commits réguliers avec messages clairs
2. **Migrations** : Ne jamais modifier une migration appliquée, créer une nouvelle
3. **Cascade Delete** : Toujours utiliser RESTRICT pour préserver l'historique
4. **Tests** : Tester chaque fonctionnalité avant de passer à la suivante
5. **Documentation** : Mettre à jour la documentation au fur et à mesure

---

**Date de création** : Automne 2025  
**Dernière mise à jour** : Automne 2025  
**Version** : 1.0
