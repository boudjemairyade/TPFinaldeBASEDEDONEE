using Microsoft.EntityFrameworkCore;
using BibliothequeApp.Domain.Entities;
using BibliothequeApp.Data.Repositories;

namespace BibliothequeApp.Data.Repositories;

public class LivreRepository : Repository<Livre>, ILivreRepository
{
    public LivreRepository(BibliothequeContext context) : base(context)
    {
    }

    public override IEnumerable<Livre> GetAll()
    {
        return _dbSet
            .Include(l => l.LivreAuteurs)
                .ThenInclude(la => la.Auteur)
            .Include(l => l.LivreCategories)
                .ThenInclude(lc => lc.Categorie)
            .ToList();
    }

    public override Livre? GetById(int id)
    {
        return _dbSet
            .Include(l => l.LivreAuteurs)
                .ThenInclude(la => la.Auteur)
            .Include(l => l.LivreCategories)
                .ThenInclude(lc => lc.Categorie)
            .FirstOrDefault(l => l.Id == id);
    }

    public IEnumerable<Livre> RechercherParTitre(string titre)
    {
        return _dbSet
            .Include(l => l.LivreAuteurs)
                .ThenInclude(la => la.Auteur)
            .Include(l => l.LivreCategories)
                .ThenInclude(lc => lc.Categorie)
            .Where(l => l.Titre.Contains(titre))
            .ToList();
    }

    public IEnumerable<Livre> RechercherParAuteur(string nomAuteur)
    {
        return _dbSet
            .Include(l => l.LivreAuteurs)
                .ThenInclude(la => la.Auteur)
            .Include(l => l.LivreCategories)
                .ThenInclude(lc => lc.Categorie)
            .Where(l => l.LivreAuteurs.Any(la => 
                la.Auteur.Nom.Contains(nomAuteur) || 
                la.Auteur.Prenom.Contains(nomAuteur)))
            .ToList();
    }

    public IEnumerable<Livre> RechercherParCategorie(int categorieId)
    {
        return _dbSet
            .Include(l => l.LivreAuteurs)
                .ThenInclude(la => la.Auteur)
            .Include(l => l.LivreCategories)
                .ThenInclude(lc => lc.Categorie)
            .Where(l => l.LivreCategories.Any(lc => lc.CategorieId == categorieId))
            .ToList();
    }

    public IEnumerable<Livre> RechercherDisponibles()
    {
        return _dbSet
            .Include(l => l.LivreAuteurs)
                .ThenInclude(la => la.Auteur)
            .Include(l => l.LivreCategories)
                .ThenInclude(lc => lc.Categorie)
            .Where(l => GetNombreExemplairesDisponibles(l.Id) > 0)
            .ToList();
    }

    public int GetNombreExemplairesDisponibles(int livreId)
    {
        var livre = _dbSet.Find(livreId);
        if (livre == null) return 0;

        var empruntsEnCours = _context.Emprunts
            .Count(e => e.LivreId == livreId && e.DateRetourEffective == null);

        return livre.QuantiteExemplaires - empruntsEnCours;
    }
}

