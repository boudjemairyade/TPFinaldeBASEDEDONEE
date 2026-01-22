using BibliothequeApp.Domain.Entities;

namespace BibliothequeApp.Business.Services;

public interface IUsagerService
{
    IEnumerable<Usager> GetAllUsagers();
    Usager? GetUsagerById(int id);
    void AddUsager(Usager usager);
    void UpdateUsager(Usager usager);
    void DeleteUsager(int id);
    IEnumerable<Usager> RechercherUsagers(string terme);
    void ActiverUsager(int id);
    void DesactiverUsager(int id);
}

