using Microsoft.EntityFrameworkCore;
using BibliothequeApp.Domain.Entities;
using BibliothequeApp.Data.Repositories;

namespace BibliothequeApp.Data.Repositories;

public class EmpruntRepository : Repository<Emprunt>, IEmpruntRepository
{
    public EmpruntRepository(BibliothequeContext context) : base(context)
    {
    }

    public override IEnumerable<Emprunt> GetAll()
    {
        return _dbSet
            .Include(e => e.Usager)
            .Include(e => e.Livre)
            .ToList();
    }

    public override Emprunt? GetById(int id)
    {
        return _dbSet
            .Include(e => e.Usager)
            .Include(e => e.Livre)
            .FirstOrDefault(e => e.Id == id);
    }

    public IEnumerable<Emprunt> GetEmpruntsParUsager(int usagerId)
    {
        return _dbSet
            .Include(e => e.Usager)
            .Include(e => e.Livre)
            .Where(e => e.UsagerId == usagerId)
            .OrderByDescending(e => e.DateEmprunt)
            .ToList();
    }

    public IEnumerable<Emprunt> GetEmpruntsEnCours()
    {
        return _dbSet
            .Include(e => e.Usager)
            .Include(e => e.Livre)
            .Where(e => e.DateRetourEffective == null && e.DateRetourPrevue >= DateTime.Now)
            .ToList();
    }

    public IEnumerable<Emprunt> GetEmpruntsEnRetard()
    {
        return _dbSet
            .Include(e => e.Usager)
            .Include(e => e.Livre)
            .Where(e => e.DateRetourEffective == null && e.DateRetourPrevue < DateTime.Now)
            .ToList();
    }

    public IEnumerable<Emprunt> GetEmpruntsRetournes()
    {
        return _dbSet
            .Include(e => e.Usager)
            .Include(e => e.Livre)
            .Where(e => e.DateRetourEffective != null)
            .ToList();
    }
}

