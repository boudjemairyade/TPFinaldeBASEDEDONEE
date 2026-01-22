using BibliothequeApp.Domain.Entities;

namespace BibliothequeApp.Business.Services;

public interface IEmpruntService
{
    IEnumerable<Emprunt> GetAllEmprunts();
    Emprunt? GetEmpruntById(int id);
    void AddEmprunt(Emprunt emprunt);
    void UpdateEmprunt(Emprunt emprunt);
    void DeleteEmprunt(int id);
    IEnumerable<Emprunt> GetEmpruntsParUsager(int usagerId);
    void RetournerEmprunt(int empruntId);
    bool PeutEmprunter(int livreId);
    decimal CalculerPenalite(int empruntId);
}

