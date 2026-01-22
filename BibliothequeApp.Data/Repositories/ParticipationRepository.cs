using Microsoft.EntityFrameworkCore;
using BibliothequeApp.Domain.Entities;
using BibliothequeApp.Data.Repositories;

namespace BibliothequeApp.Data.Repositories;

public class ParticipationRepository : Repository<Participation>, IParticipationRepository
{
    public ParticipationRepository(BibliothequeContext context) : base(context)
    {
    }

    public override IEnumerable<Participation> GetAll()
    {
        return _dbSet
            .Include(p => p.Usager)
            .Include(p => p.Activite)
            .ToList();
    }

    public override Participation? GetById(int id)
    {
        return _dbSet
            .Include(p => p.Usager)
            .Include(p => p.Activite)
            .FirstOrDefault(p => p.Id == id);
    }

    public IEnumerable<Participation> GetParticipationsParActivite(int activiteId)
    {
        return _dbSet
            .Include(p => p.Usager)
            .Include(p => p.Activite)
            .Where(p => p.ActiviteId == activiteId)
            .ToList();
    }

    public IEnumerable<Participation> GetParticipationsParUsager(int usagerId)
    {
        return _dbSet
            .Include(p => p.Usager)
            .Include(p => p.Activite)
            .Where(p => p.UsagerId == usagerId)
            .ToList();
    }
}

