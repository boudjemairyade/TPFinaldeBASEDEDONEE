using Microsoft.EntityFrameworkCore;
using BibliothequeApp.Domain.Entities;

namespace BibliothequeApp.Data;

public class BibliothequeContext : DbContext
{
    public BibliothequeContext(DbContextOptions<BibliothequeContext> options) : base(options)
    {
    }

    public DbSet<Auteur> Auteurs { get; set; }
    public DbSet<Categorie> Categories { get; set; }
    public DbSet<Livre> Livres { get; set; }
    public DbSet<LivreAuteur> LivreAuteurs { get; set; }
    public DbSet<LivreCategorie> LivreCategories { get; set; }
    public DbSet<TypeUsager> TypeUsagers { get; set; }
    public DbSet<Usager> Usagers { get; set; }
    public DbSet<Emprunt> Emprunts { get; set; }
    public DbSet<Reservation> Reservations { get; set; }
    public DbSet<RoleEmploye> RoleEmployes { get; set; }
    public DbSet<Employe> Employes { get; set; }
    public DbSet<Activite> Activites { get; set; }
    public DbSet<Participation> Participations { get; set; }
    public DbSet<Materiel> Materiels { get; set; }
    public DbSet<EmpruntMateriel> EmpruntsMateriel { get; set; }
    public DbSet<Evaluation> Evaluations { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<LivreAuteur>()
            .HasKey(la => new { la.LivreId, la.AuteurId });

        modelBuilder.Entity<LivreAuteur>()
            .HasOne(la => la.Livre)
            .WithMany(l => l.LivreAuteurs)
            .HasForeignKey(la => la.LivreId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<LivreAuteur>()
            .HasOne(la => la.Auteur)
            .WithMany(a => a.LivreAuteurs)
            .HasForeignKey(la => la.AuteurId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<LivreCategorie>()
            .HasKey(lc => new { lc.LivreId, lc.CategorieId });

        modelBuilder.Entity<LivreCategorie>()
            .HasOne(lc => lc.Livre)
            .WithMany(l => l.LivreCategories)
            .HasForeignKey(lc => lc.LivreId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<LivreCategorie>()
            .HasOne(lc => lc.Categorie)
            .WithMany(c => c.LivreCategories)
            .HasForeignKey(lc => lc.CategorieId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Usager>()
            .HasOne(u => u.TypeUsager)
            .WithMany(t => t.Usagers)
            .HasForeignKey(u => u.TypeUsagerId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Emprunt>()
            .HasOne(e => e.Usager)
            .WithMany(u => u.Emprunts)
            .HasForeignKey(e => e.UsagerId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Emprunt>()
            .HasOne(e => e.Livre)
            .WithMany(l => l.Emprunts)
            .HasForeignKey(e => e.LivreId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Reservation>()
            .HasOne(r => r.Usager)
            .WithMany(u => u.Reservations)
            .HasForeignKey(r => r.UsagerId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Reservation>()
            .HasOne(r => r.Livre)
            .WithMany(l => l.Reservations)
            .HasForeignKey(r => r.LivreId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Employe>()
            .HasOne(e => e.RoleEmploye)
            .WithMany(r => r.Employes)
            .HasForeignKey(e => e.RoleEmployeId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Activite>()
            .HasOne(a => a.Employe)
            .WithMany(e => e.Activites)
            .HasForeignKey(a => a.EmployeId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Participation>()
            .HasOne(p => p.Usager)
            .WithMany(u => u.Participations)
            .HasForeignKey(p => p.UsagerId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Participation>()
            .HasOne(p => p.Activite)
            .WithMany(a => a.Participations)
            .HasForeignKey(p => p.ActiviteId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<EmpruntMateriel>()
            .HasOne(em => em.Usager)
            .WithMany(u => u.EmpruntsMateriel)
            .HasForeignKey(em => em.UsagerId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<EmpruntMateriel>()
            .HasOne(em => em.Materiel)
            .WithMany(m => m.EmpruntsMateriel)
            .HasForeignKey(em => em.MaterielId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Evaluation>()
            .HasOne(e => e.Usager)
            .WithMany(u => u.Evaluations)
            .HasForeignKey(e => e.UsagerId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Evaluation>()
            .HasOne(e => e.Livre)
            .WithMany(l => l.Evaluations)
            .HasForeignKey(e => e.LivreId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Evaluation>()
            .HasCheckConstraint("CK_Evaluation_Note", "Note >= 1 AND Note <= 5");
    }
}

