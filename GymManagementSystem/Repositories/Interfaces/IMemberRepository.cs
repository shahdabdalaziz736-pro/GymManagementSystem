using GymManagementSystem.Entities;

namespace GymManagementSystem.Repositories.Interfaces
{
    public interface IMemberRepository : IGenericRepository<Member>
    {
        Task<Member?> GetMemberWithMembershipAsync(int id, CancellationToken ct = default);
        Task<string?> GetPhotoAsync(int id, CancellationToken ct = default);

        Task<IEnumerable<Member>> GetBookableMembersAsync(int sessionId, DateTime sessionStart, CancellationToken ct = default);
    }
}
