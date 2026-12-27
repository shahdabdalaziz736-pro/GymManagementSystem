using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Repositories.Classes
{
    public class MemberRepository : GenericRepository<Member>, IMemberRepository
    {
        public MemberRepository(GymDbContext dbContext, ILogger<GenericRepository<Member>> logger) : base(dbContext, logger)
        {
        }

        public async Task<Member?> GetMemberWithMembershipAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking()
                    .Include(M => M.MemberShips
                                    .Where(Mb => Mb.EndDate > DateTime.Now)
                                    .OrderBy(Mb => Mb.StartDate)
                                    .Take(1))
                    .ThenInclude(Mb => Mb.Plan)
                    .FirstOrDefaultAsync(M => M.Id == id, ct);
        }

        public async Task<string?> GetPhotoAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking()
                                    .Where(M => M.Id == id)
                                    .Select(M => M.Photo)
                                    .FirstOrDefaultAsync(ct);
        }
        public async Task<IEnumerable<Member>> GetBookableMembersAsync(int sessionId, DateTime sessionStart, CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking()
                .Where(M => M.MemberShips.Any(Mb => Mb.StartDate <= sessionStart && Mb.EndDate > sessionStart)
                         && !_dbContext.Bookings.Any(B => B.SessionId == sessionId && B.MemberId == M.Id))
                .OrderBy(M => M.Name)
                .ToListAsync(ct);
        }
    }
}
