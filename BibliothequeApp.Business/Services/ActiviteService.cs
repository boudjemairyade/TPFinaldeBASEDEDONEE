using BibliothequeApp.Domain.Entities;
using BibliothequeApp.Data.Repositories;

namespace BibliothequeApp.Business.Services;

public class ActiviteService : IActiviteService
{
    private readonly IActiviteRepository _activiteRepository;

    public ActiviteService(IActiviteRepository activiteRepository)
    {
        _activiteRepository = activiteRepository;
    }

    public IEnumerable<Activite> GetAllActivites()
    {
        return _activiteRepository.GetAll();
    }

    public Activite? GetActiviteById(int id)
    {
        return _activiteRepository.GetById(id);
    }

    public void AddActivite(Activite activite)
    {
        _activiteRepository.Add(activite);
        _activiteRepository.SaveChanges();
    }

    public void UpdateActivite(Activite activite)
    {
        _activiteRepository.Update(activite);
        _activiteRepository.SaveChanges();
    }

    public void DeleteActivite(int id)
    {
        var activite = _activiteRepository.GetById(id);
        if (activite != null)
        {
            _activiteRepository.Delete(activite);
            _activiteRepository.SaveChanges();
        }
    }

    public IEnumerable<Activite> GetActivitesParType(string type)
    {
        return _activiteRepository.GetActivitesParType(type);
    }

    public bool PeutParticiper(int activiteId)
    {
        var activite = _activiteRepository.GetById(activiteId);
        if (activite == null) return false;

        var nombreParticipations = _activiteRepository.GetNombreParticipations(activiteId);
        return nombreParticipations < activite.CapaciteMax;
    }
}

