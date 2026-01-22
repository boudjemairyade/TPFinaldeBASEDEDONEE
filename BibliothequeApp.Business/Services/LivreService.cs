using BibliothequeApp.Domain.Entities;
using BibliothequeApp.Data.Repositories;

namespace BibliothequeApp.Business.Services;

public class LivreService : ILivreService
{
    private readonly ILivreRepository _livreRepository;
    private readonly IRepository<LivreAuteur> _livreAuteurRepository;
    private readonly IRepository<LivreCategorie> _livreCategorieRepository;

    public LivreService(
        ILivreRepository livreRepository,
        IRepository<LivreAuteur> livreAuteurRepository,
        IRepository<LivreCategorie> livreCategorieRepository)
    {
        _livreRepository = livreRepository;
        _livreAuteurRepository = livreAuteurRepository;
        _livreCategorieRepository = livreCategorieRepository;
    }

    public IEnumerable<Livre> GetAllLivres()
    {
        return _livreRepository.GetAll();
    }

    public Livre? GetLivreById(int id)
    {
        return _livreRepository.GetById(id);
    }

    public void AddLivre(Livre livre)
    {
        _livreRepository.Add(livre);
        _livreRepository.SaveChanges();
    }

    public void UpdateLivre(Livre livre)
    {
        _livreRepository.Update(livre);
        _livreRepository.SaveChanges();
    }

    public void DeleteLivre(int id)
    {
        var livre = _livreRepository.GetById(id);
        if (livre != null)
        {
            _livreRepository.Delete(livre);
            _livreRepository.SaveChanges();
        }
    }

    public IEnumerable<Livre> RechercherLivres(string terme)
    {
        var parTitre = _livreRepository.RechercherParTitre(terme);
        var parAuteur = _livreRepository.RechercherParAuteur(terme);
        return parTitre.Union(parAuteur).Distinct();
    }

    public IEnumerable<Livre> GetLivresDisponibles()
    {
        return _livreRepository.RechercherDisponibles();
    }

    public int GetNombreExemplairesDisponibles(int livreId)
    {
        return _livreRepository.GetNombreExemplairesDisponibles(livreId);
    }

    public void AjouterAuteurAuLivre(int livreId, int auteurId)
    {
        var livreAuteur = new LivreAuteur
        {
            LivreId = livreId,
            AuteurId = auteurId
        };
        _livreAuteurRepository.Add(livreAuteur);
        _livreAuteurRepository.SaveChanges();
    }

    public void AjouterCategorieAuLivre(int livreId, int categorieId)
    {
        var livreCategorie = new LivreCategorie
        {
            LivreId = livreId,
            CategorieId = categorieId
        };
        _livreCategorieRepository.Add(livreCategorie);
        _livreCategorieRepository.SaveChanges();
    }
}

