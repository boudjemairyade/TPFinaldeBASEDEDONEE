using Microsoft.EntityFrameworkCore;
using BibliothequeApp.Domain.Entities;

namespace BibliothequeApp.Data;

public static class DbSeeder
{
    public static void Seed(BibliothequeContext context)
    {
        if (context.Livres.Any())
        {
            Console.WriteLine("La base de données contient déjà des données. Remplissage ignoré.");
            return;
        }

        Console.WriteLine("Début du remplissage de la base de données...");
        var typeEtudiant = new TypeUsager { Nom = "Étudiant", Description = "Étudiant inscrit" };
        var typeEmploye = new TypeUsager { Nom = "Employé", Description = "Employé de l'établissement" };
        var typeExterne = new TypeUsager { Nom = "Externe", Description = "Usager externe" };
        context.TypeUsagers.AddRange(typeEtudiant, typeEmploye, typeExterne);
        context.SaveChanges();

        var roleBibliothecaire = new RoleEmploye { Nom = "Bibliothécaire", Description = "Gestion des livres et usagers" };
        var roleAdministrateur = new RoleEmploye { Nom = "Administrateur", Description = "Administration complète" };
        var roleTechnicien = new RoleEmploye { Nom = "Technicien", Description = "Maintenance et support" };
        context.RoleEmployes.AddRange(roleBibliothecaire, roleAdministrateur, roleTechnicien);
        context.SaveChanges();

        var employe1 = new Employe
        {
            Nom = "Dupont",
            Prenom = "Marie",
            Email = "marie.dupont@bibliotheque.ca",
            Telephone = "514-123-4567",
            RoleEmployeId = roleBibliothecaire.Id
        };
        var employe2 = new Employe
        {
            Nom = "Martin",
            Prenom = "Jean",
            Email = "jean.martin@bibliotheque.ca",
            Telephone = "514-234-5678",
            RoleEmployeId = roleAdministrateur.Id
        };
        context.Employes.AddRange(employe1, employe2);
        context.SaveChanges();

        var categorieRoman = new Categorie { Nom = "Roman", Description = "Romans et fictions" };
        var categorieScience = new Categorie { Nom = "Sciences", Description = "Livres scientifiques" };
        var categorieHistoire = new Categorie { Nom = "Histoire", Description = "Livres historiques" };
        var categorieInformatique = new Categorie { Nom = "Informatique", Description = "Livres sur l'informatique" };
        context.Categories.AddRange(categorieRoman, categorieScience, categorieHistoire, categorieInformatique);
        context.SaveChanges();

        var auteur1 = new Auteur
        {
            Nom = "Tremblay",
            Prenom = "Michel",
            DateNaissance = new DateTime(1960, 5, 15),
            Nationalite = "Canadienne"
        };
        var auteur2 = new Auteur
        {
            Nom = "Garcia",
            Prenom = "Isabel",
            DateNaissance = new DateTime(1975, 8, 20),
            Nationalite = "Espagnole"
        };
        var auteur3 = new Auteur
        {
            Nom = "Smith",
            Prenom = "John",
            DateNaissance = new DateTime(1980, 3, 10),
            Nationalite = "Américaine"
        };
        var auteur4 = new Auteur
        {
            Nom = "Dubois",
            Prenom = "Sophie",
            DateNaissance = new DateTime(1970, 11, 25),
            Nationalite = "Française"
        };
        context.Auteurs.AddRange(auteur1, auteur2, auteur3, auteur4);
        context.SaveChanges();

        var livre1 = new Livre
        {
            Titre = "Le Code Secret",
            Isbn = "978-2-1234-5678-9",
            QuantiteExemplaires = 5,
            DatePublication = new DateTime(2020, 1, 15),
            Description = "Un thriller captivant sur les secrets de programmation"
        };
        var livre2 = new Livre
        {
            Titre = "Histoire du Québec",
            Isbn = "978-2-2345-6789-0",
            QuantiteExemplaires = 3,
            DatePublication = new DateTime(2019, 6, 20),
            Description = "Une histoire complète du Québec depuis ses débuts"
        };
        var livre3 = new Livre
        {
            Titre = "Introduction à C#",
            Isbn = "978-2-3456-7890-1",
            QuantiteExemplaires = 4,
            DatePublication = new DateTime(2021, 3, 10),
            Description = "Guide complet pour apprendre C#"
        };
        var livre4 = new Livre
        {
            Titre = "Les Aventures de l'Esprit",
            Isbn = "978-2-4567-8901-2",
            QuantiteExemplaires = 2,
            DatePublication = new DateTime(2018, 9, 5),
            Description = "Un roman philosophique moderne"
        };
        context.Livres.AddRange(livre1, livre2, livre3, livre4);
        context.SaveChanges();

        context.LivreAuteurs.AddRange(
            new LivreAuteur { LivreId = livre1.Id, AuteurId = auteur1.Id },
            new LivreAuteur { LivreId = livre2.Id, AuteurId = auteur2.Id },
            new LivreAuteur { LivreId = livre3.Id, AuteurId = auteur3.Id },
            new LivreAuteur { LivreId = livre4.Id, AuteurId = auteur4.Id }
        );
        context.SaveChanges();

        context.LivreCategories.AddRange(
            new LivreCategorie { LivreId = livre1.Id, CategorieId = categorieInformatique.Id },
            new LivreCategorie { LivreId = livre1.Id, CategorieId = categorieRoman.Id },
            new LivreCategorie { LivreId = livre2.Id, CategorieId = categorieHistoire.Id },
            new LivreCategorie { LivreId = livre3.Id, CategorieId = categorieInformatique.Id },
            new LivreCategorie { LivreId = livre4.Id, CategorieId = categorieRoman.Id }
        );
        context.SaveChanges();

        // 9. Créer les Usagers
        var usager1 = new Usager
        {
            Nom = "Lavoie",
            Prenom = "Pierre",
            Email = "pierre.lavoie@email.com",
            Telephone = "514-345-6789",
            Adresse = "123 Rue Principale, Montréal, QC",
            EstActif = true,
            DateInscription = new DateTime(2023, 1, 10),
            TypeUsagerId = typeEtudiant.Id
        };
        var usager2 = new Usager
        {
            Nom = "Bernard",
            Prenom = "Julie",
            Email = "julie.bernard@email.com",
            Telephone = "514-456-7890",
            Adresse = "456 Avenue des Érables, Québec, QC",
            EstActif = true,
            DateInscription = new DateTime(2023, 2, 15),
            TypeUsagerId = typeEmploye.Id
        };
        var usager3 = new Usager
        {
            Nom = "Roy",
            Prenom = "Marc",
            Email = "marc.roy@email.com",
            Telephone = "514-567-8901",
            Adresse = "789 Boulevard Saint-Laurent, Montréal, QC",
            EstActif = true,
            DateInscription = new DateTime(2023, 3, 20),
            TypeUsagerId = typeExterne.Id
        };
        context.Usagers.AddRange(usager1, usager2, usager3);
        context.SaveChanges();

        var emprunt1 = new Emprunt
        {
            UsagerId = usager1.Id,
            LivreId = livre1.Id,
            DateEmprunt = new DateTime(2024, 1, 5),
            DateRetourPrevue = new DateTime(2024, 1, 19),
            DateRetourEffective = null
        };
        var emprunt2 = new Emprunt
        {
            UsagerId = usager2.Id,
            LivreId = livre2.Id,
            DateEmprunt = new DateTime(2024, 1, 10),
            DateRetourPrevue = new DateTime(2024, 1, 24),
            DateRetourEffective = new DateTime(2024, 1, 22)
        };
        var emprunt3 = new Emprunt
        {
            UsagerId = usager3.Id,
            LivreId = livre3.Id,
            DateEmprunt = new DateTime(2023, 12, 15),
            DateRetourPrevue = new DateTime(2023, 12, 29),
            DateRetourEffective = new DateTime(2024, 1, 5),
            Penalite = 17.50m // 7 jours de retard * 2.50$
        };
        context.Emprunts.AddRange(emprunt1, emprunt2, emprunt3);
        context.SaveChanges();

        var activite1 = new Activite
        {
            Titre = "Concours de Lecture d'Été",
            Type = "Concours",
            Description = "Concours annuel de lecture pour tous les usagers",
            DateActivite = new DateTime(2024, 7, 15, 14, 0, 0),
            CapaciteMax = 50,
            EmployeId = employe1.Id
        };
        var activite2 = new Activite
        {
            Titre = "Conférence sur l'Histoire du Québec",
            Type = "Événement",
            Description = "Conférence animée par un historien renommé",
            DateActivite = new DateTime(2024, 8, 20, 18, 30, 0),
            CapaciteMax = 100,
            EmployeId = employe2.Id
        };
        context.Activites.AddRange(activite1, activite2);
        context.SaveChanges();

        var participation1 = new Participation
        {
            UsagerId = usager1.Id,
            ActiviteId = activite1.Id,
            DateInscription = new DateTime(2024, 6, 1),
            EstPresent = false
        };
        var participation2 = new Participation
        {
            UsagerId = usager2.Id,
            ActiviteId = activite1.Id,
            DateInscription = new DateTime(2024, 6, 5),
            EstPresent = false
        };
        var participation3 = new Participation
        {
            UsagerId = usager3.Id,
            ActiviteId = activite2.Id,
            DateInscription = new DateTime(2024, 7, 1),
            EstPresent = false
        };
        context.Participations.AddRange(participation1, participation2, participation3);
        context.SaveChanges();

        // 13. Créer le Matériel
        var materiel1 = new Materiel
        {
            Nom = "Ordinateur Portable Dell",
            Type = "Ordinateur portable",
            Description = "Ordinateur portable Dell Inspiron 15",
            NumeroSerie = "DL-2023-001",
            EstDisponible = true,
            Etat = "Bon"
        };
        var materiel2 = new Materiel
        {
            Nom = "Projecteur Epson",
            Type = "Projecteur",
            Description = "Projecteur Epson HD pour présentations",
            NumeroSerie = "EP-2023-002",
            EstDisponible = true,
            Etat = "Bon"
        };
        var materiel3 = new Materiel
        {
            Nom = "Tablette iPad",
            Type = "Tablette",
            Description = "iPad Pro 12.9 pouces",
            NumeroSerie = "IP-2023-003",
            EstDisponible = false,
            Etat = "Moyen"
        };
        context.Materiels.AddRange(materiel1, materiel2, materiel3);
        context.SaveChanges();

        var empruntMateriel1 = new EmpruntMateriel
        {
            UsagerId = usager1.Id,
            MaterielId = materiel1.Id,
            DateEmprunt = new DateTime(2024, 1, 8),
            DateRetourPrevue = new DateTime(2024, 1, 15),
            DateRetourEffective = null
        };
        var empruntMateriel2 = new EmpruntMateriel
        {
            UsagerId = usager2.Id,
            MaterielId = materiel2.Id,
            DateEmprunt = new DateTime(2024, 1, 12),
            DateRetourPrevue = new DateTime(2024, 1, 19),
            DateRetourEffective = new DateTime(2024, 1, 18)
        };
        context.EmpruntsMateriel.AddRange(empruntMateriel1, empruntMateriel2);
        context.SaveChanges();

        var evaluation1 = new Evaluation
        {
            UsagerId = usager1.Id,
            LivreId = livre1.Id,
            Note = 5,
            Commentaire = "Excellent livre, très captivant!",
            DateEvaluation = new DateTime(2024, 1, 20)
        };
        var evaluation2 = new Evaluation
        {
            UsagerId = usager2.Id,
            LivreId = livre2.Id,
            Note = 4,
            Commentaire = "Très instructif, bien documenté.",
            DateEvaluation = new DateTime(2024, 1, 25)
        };
        var evaluation3 = new Evaluation
        {
            UsagerId = usager3.Id,
            LivreId = livre3.Id,
            Note = 5,
            Commentaire = "Parfait pour débuter en C#!",
            DateEvaluation = new DateTime(2024, 1, 10)
        };
        context.Evaluations.AddRange(evaluation1, evaluation2, evaluation3);
        context.SaveChanges();

        var reservation1 = new Reservation
        {
            UsagerId = usager1.Id,
            LivreId = livre4.Id,
            DateReservation = new DateTime(2024, 1, 22),
            DateExpiration = new DateTime(2024, 2, 5),
            EstActive = true
        };
        context.Reservations.Add(reservation1);
        context.SaveChanges();

        Console.WriteLine("Remplissage de la base de données terminé avec succès!");
        Console.WriteLine($"- {context.TypeUsagers.Count()} types d'usagers");
        Console.WriteLine($"- {context.RoleEmployes.Count()} rôles d'employés");
        Console.WriteLine($"- {context.Employes.Count()} employés");
        Console.WriteLine($"- {context.Categories.Count()} catégories");
        Console.WriteLine($"- {context.Auteurs.Count()} auteurs");
        Console.WriteLine($"- {context.Livres.Count()} livres");
        Console.WriteLine($"- {context.Usagers.Count()} usagers");
        Console.WriteLine($"- {context.Emprunts.Count()} emprunts");
        Console.WriteLine($"- {context.Activites.Count()} activités");
        Console.WriteLine($"- {context.Participations.Count()} participations");
        Console.WriteLine($"- {context.Materiels.Count()} matériels");
        Console.WriteLine($"- {context.EmpruntsMateriel.Count()} emprunts de matériel");
        Console.WriteLine($"- {context.Evaluations.Count()} évaluations");
        Console.WriteLine($"- {context.Reservations.Count()} réservations");
    }
}
