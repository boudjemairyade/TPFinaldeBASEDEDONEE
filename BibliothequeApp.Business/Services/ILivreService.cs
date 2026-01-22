using BibliothequeApp.Domain.Entities;

namespace BibliothequeApp.Business.Services;

public interface ILivreService
{
    IEnumerable<Livre> GetAllLivres();
    Livre? GetLivreById(int id);
    void AddLivre(Livre livre);
    void UpdateLivre(Livre livre);
    void DeleteLivre(int id);
    IEnumerable<Livre> RechercherLivres(string terme);
    IEnumerable<Livre> GetLivresDisponibles();
    int GetNombreExemplairesDisponibles(int livreId);
    void AjouterAuteurAuLivre(int livreId, int auteurId);
    void AjouterCategorieAuLivre(int livreId, int categorieId);
}

