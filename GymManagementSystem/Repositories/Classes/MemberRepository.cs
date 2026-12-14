using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Repositories.Classes
{
    public class MemberRepository : GenericRepository<Member>, IMemberRepository
    {
   
        public MemberRepository(GymDbContext dbContext) : base(dbContext)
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
    }
}
