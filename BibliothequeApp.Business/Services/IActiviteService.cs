using BibliothequeApp.Domain.Entities;

namespace BibliothequeApp.Business.Services;

public interface IActiviteService
{
    IEnumerable<Activite> GetAllActivites();
    Activite? GetActiviteById(int id);
    void AddActivite(Activite activite);
    void UpdateActivite(Activite activite);
    void DeleteActivite(int id);
    IEnumerable<Activite> GetActivitesParType(string type);
    bool PeutParticiper(int activiteId);
}

