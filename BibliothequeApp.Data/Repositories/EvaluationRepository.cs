using Microsoft.EntityFrameworkCore;
using BibliothequeApp.Domain.Entities;
using BibliothequeApp.Data.Repositories;

namespace BibliothequeApp.Data.Repositories;

public class EvaluationRepository : Repository<Evaluation>, IEvaluationRepository
{
    public EvaluationRepository(BibliothequeContext context) : base(context)
    {
    }

    public override IEnumerable<Evaluation> GetAll()
    {
        return _dbSet
            .Include(e => e.Usager)
            .Include(e => e.Livre)
            .ToList();
    }

    public override Evaluation? GetById(int id)
    {
        return _dbSet
            .Include(e => e.Usager)
            .Include(e => e.Livre)
            .FirstOrDefault(e => e.Id == id);
    }

    public IEnumerable<Evaluation> GetEvaluationsParLivre(int livreId)
    {
        return _dbSet
            .Include(e => e.Usager)
            .Include(e => e.Livre)
            .Where(e => e.LivreId == livreId)
            .OrderByDescending(e => e.DateEvaluation)
            .ToList();
    }

    public double GetMoyenneEvaluation(int livreId)
    {
        var evaluations = _dbSet
            .Where(e => e.LivreId == livreId)
            .Select(e => e.Note)
            .ToList();

        if (evaluations.Any())
            return evaluations.Average();

        return 0;
    }
}

