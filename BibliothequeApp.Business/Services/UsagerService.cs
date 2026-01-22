using BibliothequeApp.Domain.Entities;
using BibliothequeApp.Data.Repositories;

namespace BibliothequeApp.Business.Services;

public class UsagerService : IUsagerService
{
    private readonly IUsagerRepository _usagerRepository;

    public UsagerService(IUsagerRepository usagerRepository)
    {
        _usagerRepository = usagerRepository;
    }

    public IEnumerable<Usager> GetAllUsagers()
    {
        return _usagerRepository.GetAll();
    }

    public Usager? GetUsagerById(int id)
    {
        return _usagerRepository.GetById(id);
    }

    public void AddUsager(Usager usager)
    {
        _usagerRepository.Add(usager);
        _usagerRepository.SaveChanges();
    }

    public void UpdateUsager(Usager usager)
    {
        _usagerRepository.Update(usager);
        _usagerRepository.SaveChanges();
    }

    public void DeleteUsager(int id)
    {
        var usager = _usagerRepository.GetById(id);
        if (usager != null)
        {
            _usagerRepository.Delete(usager);
            _usagerRepository.SaveChanges();
        }
    }

    public IEnumerable<Usager> RechercherUsagers(string terme)
    {
        return _usagerRepository.RechercherParNom(terme);
    }

    public void ActiverUsager(int id)
    {
        var usager = _usagerRepository.GetById(id);
        if (usager != null)
        {
            usager.EstActif = true;
            _usagerRepository.Update(usager);
            _usagerRepository.SaveChanges();
        }
    }

    public void DesactiverUsager(int id)
    {
        var usager = _usagerRepository.GetById(id);
        if (usager != null)
        {
            usager.EstActif = false;
            _usagerRepository.Update(usager);
            _usagerRepository.SaveChanges();
        }
    }
}

