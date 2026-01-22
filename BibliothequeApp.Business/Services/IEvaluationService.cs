using BibliothequeApp.Domain.Entities;

namespace BibliothequeApp.Business.Services;

public interface IEvaluationService
{
    IEnumerable<Evaluation> GetAllEvaluations();
    Evaluation? GetEvaluationById(int id);
    void AddEvaluation(Evaluation evaluation);
    void UpdateEvaluation(Evaluation evaluation);
    void DeleteEvaluation(int id);
    IEnumerable<Evaluation> GetEvaluationsParLivre(int livreId);
    double GetMoyenneEvaluation(int livreId);
}

