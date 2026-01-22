using BibliothequeApp.Domain.Entities;

namespace BibliothequeApp.Data.Repositories;

public interface ILivreRepository : IRepository<Livre>
{
    IEnumerable<Livre> RechercherParTitre(string titre);
    IEnumerable<Livre> RechercherParAuteur(string nomAuteur);
    IEnumerable<Livre> RechercherParCategorie(int categorieId);
    IEnumerable<Livre> RechercherDisponibles();
    int GetNombreExemplairesDisponibles(int livreId);
}

