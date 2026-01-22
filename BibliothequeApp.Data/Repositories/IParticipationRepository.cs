using BibliothequeApp.Domain.Entities;

namespace BibliothequeApp.Data.Repositories;

public interface IParticipationRepository : IRepository<Participation>
{
    IEnumerable<Participation> GetParticipationsParActivite(int activiteId);
    IEnumerable<Participation> GetParticipationsParUsager(int usagerId);
}

