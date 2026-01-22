using BibliothequeApp.Domain.Entities;

namespace BibliothequeApp.Data.Repositories;

public interface IEvaluationRepository : IRepository<Evaluation>
{
    IEnumerable<Evaluation> GetEvaluationsParLivre(int livreId);
    double GetMoyenneEvaluation(int livreId);
}

