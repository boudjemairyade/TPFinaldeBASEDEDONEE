using BibliothequeApp.Domain.Entities;

namespace BibliothequeApp.Data.Repositories;

public interface IActiviteRepository : IRepository<Activite>
{
    IEnumerable<Activite> GetActivitesParType(string type);
    IEnumerable<Activite> GetActivitesParEmploye(int employeId);
    int GetNombreParticipations(int activiteId);
}

