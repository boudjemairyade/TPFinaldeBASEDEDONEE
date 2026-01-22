using Microsoft.EntityFrameworkCore;
using BibliothequeApp.Domain.Entities;
using BibliothequeApp.Data.Repositories;

namespace BibliothequeApp.Data.Repositories;

public class UsagerRepository : Repository<Usager>, IUsagerRepository
{
    public UsagerRepository(BibliothequeContext context) : base(context)
    {
    }

    public override IEnumerable<Usager> GetAll()
    {
        return _dbSet
            .Include(u => u.TypeUsager)
            .ToList();
    }

    public override Usager? GetById(int id)
    {
        return _dbSet
            .Include(u => u.TypeUsager)
            .FirstOrDefault(u => u.Id == id);
    }

    public IEnumerable<Usager> RechercherParNom(string nom)
    {
        return _dbSet
            .Include(u => u.TypeUsager)
            .Where(u => u.Nom.Contains(nom) || u.Prenom.Contains(nom))
            .ToList();
    }

    public IEnumerable<Usager> GetUsagersActifs()
    {
        return _dbSet
            .Include(u => u.TypeUsager)
            .Where(u => u.EstActif)
            .ToList();
    }

    public IEnumerable<Usager> GetUsagersInactifs()
    {
        return _dbSet
            .Include(u => u.TypeUsager)
            .Where(u => !u.EstActif)
            .ToList();
    }
}

