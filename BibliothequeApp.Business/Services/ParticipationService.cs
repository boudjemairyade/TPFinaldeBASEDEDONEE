using BibliothequeApp.Domain.Entities;
using BibliothequeApp.Data.Repositories;

namespace BibliothequeApp.Business.Services;

public class ParticipationService : IParticipationService
{
    private readonly IParticipationRepository _participationRepository;
    private readonly IActiviteService _activiteService;

    public ParticipationService(
        IParticipationRepository participationRepository,
        IActiviteService activiteService)
    {
        _participationRepository = participationRepository;
        _activiteService = activiteService;
    }

    public IEnumerable<Participation> GetAllParticipations()
    {
        return _participationRepository.GetAll();
    }

    public Participation? GetParticipationById(int id)
    {
        return _participationRepository.GetById(id);
    }

    public void AddParticipation(Participation participation)
    {
        if (!_activiteService.PeutParticiper(participation.ActiviteId))
            throw new InvalidOperationException("La capacité maximale de l'activité est atteinte.");

        _participationRepository.Add(participation);
        _participationRepository.SaveChanges();
    }

    public void UpdateParticipation(Participation participation)
    {
        _participationRepository.Update(participation);
        _participationRepository.SaveChanges();
    }

    public void DeleteParticipation(int id)
    {
        var participation = _participationRepository.GetById(id);
        if (participation != null)
        {
            _participationRepository.Delete(participation);
            _participationRepository.SaveChanges();
        }
    }

    public IEnumerable<Participation> GetParticipationsParActivite(int activiteId)
    {
        return _participationRepository.GetParticipationsParActivite(activiteId);
    }

    public IEnumerable<Participation> GetParticipationsParUsager(int usagerId)
    {
        return _participationRepository.GetParticipationsParUsager(usagerId);
    }
}

