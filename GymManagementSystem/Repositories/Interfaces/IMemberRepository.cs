using GymManagementSystem.Entities;

namespace GymManagementSystem.Repositories.Interfaces
{
    public interface IMemberRepository : IGenericRepository<Member>
    {
        Task<Member?> GetMemberWithMembershipAsync(int id, CancellationToken ct = default);
    }
}
