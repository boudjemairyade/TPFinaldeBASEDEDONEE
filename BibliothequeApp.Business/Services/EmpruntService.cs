using BibliothequeApp.Domain.Entities;
using BibliothequeApp.Data.Repositories;

namespace BibliothequeApp.Business.Services;

public class EmpruntService : IEmpruntService
{
    private readonly IEmpruntRepository _empruntRepository;
    private readonly ILivreRepository _livreRepository;

    public EmpruntService(
        IEmpruntRepository empruntRepository,
        ILivreRepository livreRepository)
    {
        _empruntRepository = empruntRepository;
        _livreRepository = livreRepository;
    }

    public IEnumerable<Emprunt> GetAllEmprunts()
    {
        return _empruntRepository.GetAll();
    }

    public Emprunt? GetEmpruntById(int id)
    {
        return _empruntRepository.GetById(id);
    }

    public void AddEmprunt(Emprunt emprunt)
    {
        if (!PeutEmprunter(emprunt.LivreId))
            throw new InvalidOperationException("Aucun exemplaire disponible pour ce livre.");

        _empruntRepository.Add(emprunt);
        _empruntRepository.SaveChanges();
    }

    public void UpdateEmprunt(Emprunt emprunt)
    {
        _empruntRepository.Update(emprunt);
        _empruntRepository.SaveChanges();
    }

    public void DeleteEmprunt(int id)
    {
        var emprunt = _empruntRepository.GetById(id);
        if (emprunt != null)
        {
            _empruntRepository.Delete(emprunt);
            _empruntRepository.SaveChanges();
        }
    }

    public IEnumerable<Emprunt> GetEmpruntsParUsager(int usagerId)
    {
        return _empruntRepository.GetEmpruntsParUsager(usagerId);
    }

    public void RetournerEmprunt(int empruntId)
    {
        var emprunt = _empruntRepository.GetById(empruntId);
        if (emprunt != null)
        {
            emprunt.DateRetourEffective = DateTime.Now;
            emprunt.Penalite = CalculerPenalite(empruntId);
            _empruntRepository.Update(emprunt);
            _empruntRepository.SaveChanges();
        }
    }

    public bool PeutEmprunter(int livreId)
    {
        return _livreRepository.GetNombreExemplairesDisponibles(livreId) > 0;
    }

    public decimal CalculerPenalite(int empruntId)
    {
        var emprunt = _empruntRepository.GetById(empruntId);
        if (emprunt == null || emprunt.DateRetourEffective == null)
            return 0;

        if (emprunt.DateRetourEffective.Value > emprunt.DateRetourPrevue)
        {
            var joursRetard = (emprunt.DateRetourEffective.Value - emprunt.DateRetourPrevue).Days;
            return joursRetard * 2.50m;
        }

        return 0;
    }
}

