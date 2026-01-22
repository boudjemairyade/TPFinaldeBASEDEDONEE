using BibliothequeApp.Domain.Entities;

namespace BibliothequeApp.Data.Repositories;

public interface IUsagerRepository : IRepository<Usager>
{
    IEnumerable<Usager> RechercherParNom(string nom);
    IEnumerable<Usager> GetUsagersActifs();
    IEnumerable<Usager> GetUsagersInactifs();
}

