using BibliothequeApp.Domain.Entities;

namespace BibliothequeApp.Business.Services;

public interface IMaterielService
{
    IEnumerable<Materiel> GetAllMateriels();
    Materiel? GetMaterielById(int id);
    void AddMateriel(Materiel materiel);
    void UpdateMateriel(Materiel materiel);
    void DeleteMateriel(int id);
    IEnumerable<Materiel> GetMaterielsDisponibles();
}

