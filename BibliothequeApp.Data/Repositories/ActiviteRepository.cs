using Microsoft.EntityFrameworkCore;
using BibliothequeApp.Domain.Entities;
using BibliothequeApp.Data.Repositories;

namespace BibliothequeApp.Data.Repositories;

public class ActiviteRepository : Repository<Activite>, IActiviteRepository
{
    public ActiviteRepository(BibliothequeContext context) : base(context)
    {
    }

    public override IEnumerable<Activite> GetAll()
    {
        return _dbSet
            .Include(a => a.Employe)
            .Include(a => a.Participations)
            .ToList();
    }

    public override Activite? GetById(int id)
    {
        return _dbSet
            .Include(a => a.Employe)
            .Include(a => a.Participations)
            .FirstOrDefault(a => a.Id == id);
    }

    public IEnumerable<Activite> GetActivitesParType(string type)
    {
        return _dbSet
            .Include(a => a.Employe)
            .Include(a => a.Participations)
            .Where(a => a.Type == type)
            .ToList();
    }

    public IEnumerable<Activite> GetActivitesParEmploye(int employeId)
    {
        return _dbSet
            .Include(a => a.Employe)
            .Include(a => a.Participations)
            .Where(a => a.EmployeId == employeId)
            .ToList();
    }

    public int GetNombreParticipations(int activiteId)
    {
        return _context.Participations
            .Count(p => p.ActiviteId == activiteId);
    }
}

