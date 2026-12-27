using GymManagementSystem.Entities;

namespace GymManagementSystem.Repositories.Interfaces
{
    public interface ISessionRepository : IGenericRepository<Session>
    {
        Task<IEnumerable<Session>> GetAllSessionsWithTrainerAsync(CancellationToken ct = default);

        Task<Session?> GetSessionWithTrainerAsync(int id, CancellationToken ct = default);
    }
}
