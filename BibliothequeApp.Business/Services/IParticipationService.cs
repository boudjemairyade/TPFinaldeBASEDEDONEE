using BibliothequeApp.Domain.Entities;

namespace BibliothequeApp.Business.Services;

public interface IParticipationService
{
    IEnumerable<Participation> GetAllParticipations();
    Participation? GetParticipationById(int id);
    void AddParticipation(Participation participation);
    void UpdateParticipation(Participation participation);
    void DeleteParticipation(int id);
    IEnumerable<Participation> GetParticipationsParActivite(int activiteId);
    IEnumerable<Participation> GetParticipationsParUsager(int usagerId);
}

