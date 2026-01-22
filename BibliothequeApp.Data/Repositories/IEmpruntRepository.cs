using BibliothequeApp.Domain.Entities;

namespace BibliothequeApp.Data.Repositories;

public interface IEmpruntRepository : IRepository<Emprunt>
{
    IEnumerable<Emprunt> GetEmpruntsParUsager(int usagerId);
    IEnumerable<Emprunt> GetEmpruntsEnCours();
    IEnumerable<Emprunt> GetEmpruntsEnRetard();
    IEnumerable<Emprunt> GetEmpruntsRetournes();
}

