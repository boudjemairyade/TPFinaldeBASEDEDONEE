using BibliothequeApp.Domain.Entities;
using BibliothequeApp.Data.Repositories;

namespace BibliothequeApp.Business.Services;

public class MaterielService : IMaterielService
{
    private readonly IMaterielRepository _materielRepository;

    public MaterielService(IMaterielRepository materielRepository)
    {
        _materielRepository = materielRepository;
    }

    public IEnumerable<Materiel> GetAllMateriels()
    {
        return _materielRepository.GetAll();
    }

    public Materiel? GetMaterielById(int id)
    {
        return _materielRepository.GetById(id);
    }

    public void AddMateriel(Materiel materiel)
    {
        _materielRepository.Add(materiel);
        _materielRepository.SaveChanges();
    }

    public void UpdateMateriel(Materiel materiel)
    {
        _materielRepository.Update(materiel);
        _materielRepository.SaveChanges();
    }

    public void DeleteMateriel(int id)
    {
        var materiel = _materielRepository.GetById(id);
        if (materiel != null)
        {
            _materielRepository.Delete(materiel);
            _materielRepository.SaveChanges();
        }
    }

    public IEnumerable<Materiel> GetMaterielsDisponibles()
    {
        return _materielRepository.GetMaterielsDisponibles();
    }
}

