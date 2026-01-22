using BibliothequeApp.Domain.Entities;
using BibliothequeApp.Data.Repositories;

namespace BibliothequeApp.Business.Services;

public class EvaluationService : IEvaluationService
{
    private readonly IEvaluationRepository _evaluationRepository;

    public EvaluationService(IEvaluationRepository evaluationRepository)
    {
        _evaluationRepository = evaluationRepository;
    }

    public IEnumerable<Evaluation> GetAllEvaluations()
    {
        return _evaluationRepository.GetAll();
    }

    public Evaluation? GetEvaluationById(int id)
    {
        return _evaluationRepository.GetById(id);
    }

    public void AddEvaluation(Evaluation evaluation)
    {
        if (evaluation.Note < 1 || evaluation.Note > 5)
            throw new ArgumentException("La note doit être entre 1 et 5.");

        _evaluationRepository.Add(evaluation);
        _evaluationRepository.SaveChanges();
    }

    public void UpdateEvaluation(Evaluation evaluation)
    {
        if (evaluation.Note < 1 || evaluation.Note > 5)
            throw new ArgumentException("La note doit être entre 1 et 5.");

        _evaluationRepository.Update(evaluation);
        _evaluationRepository.SaveChanges();
    }

    public void DeleteEvaluation(int id)
    {
        var evaluation = _evaluationRepository.GetById(id);
        if (evaluation != null)
        {
            _evaluationRepository.Delete(evaluation);
            _evaluationRepository.SaveChanges();
        }
    }

    public IEnumerable<Evaluation> GetEvaluationsParLivre(int livreId)
    {
        return _evaluationRepository.GetEvaluationsParLivre(livreId);
    }

    public double GetMoyenneEvaluation(int livreId)
    {
        return _evaluationRepository.GetMoyenneEvaluation(livreId);
    }
}

