using Microsoft.EntityFrameworkCore;
using BibliothequeApp.Domain.Entities;
using BibliothequeApp.Data.Repositories;

namespace BibliothequeApp.Data.Repositories;

public class MaterielRepository : Repository<Materiel>, IMaterielRepository
{
    public MaterielRepository(BibliothequeContext context) : base(context)
    {
    }

    public IEnumerable<Materiel> GetMaterielsDisponibles()
    {
        return _dbSet
            .Where(m => m.EstDisponible)
            .ToList();
    }

    public IEnumerable<Materiel> RechercherParType(string type)
    {
        return _dbSet
            .Where(m => m.Type == type)
            .ToList();
    }
}

