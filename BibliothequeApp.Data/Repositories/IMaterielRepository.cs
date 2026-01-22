using BibliothequeApp.Domain.Entities;

namespace BibliothequeApp.Data.Repositories;

public interface IMaterielRepository : IRepository<Materiel>
{
    IEnumerable<Materiel> GetMaterielsDisponibles();
    IEnumerable<Materiel> RechercherParType(string type);
}

