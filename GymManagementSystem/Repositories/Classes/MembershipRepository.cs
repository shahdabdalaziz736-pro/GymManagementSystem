using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Classes
{
    public class MembershipRepository : GenericRepository<MemberShip>, IMembershipRepository
    {
        public MembershipRepository(GymDbContext dbContext, ILogger<GenericRepository<MemberShip>> logger) : base(dbContext, logger)
        {
        }

        public async Task<IEnumerable<MemberShip>> GetAllMembershipsWithMemberAndPlanAsync(Expression<Func<MemberShip, bool>>? predicate = null, CancellationToken ct = default)
        {
            IQueryable<MemberShip> query = _dbContext.MemberShips.AsNoTracking()
                                                .Include(M => M.Member)
                                                .Include(M => M.Plan);

            if (predicate is not null)
            {
                query = query.Where(predicate);
            }

            return await query.OrderBy(M => M.StartDate).ToListAsync(ct);
        }

        public async Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime dateTime, CancellationToken ct = default)
        {
            return await _dbContext.MemberShips.AsNoTracking()
                                    .Where(M => M.MemberId == memberId && M.EndDate > dateTime)
                                    .Select(M => M.EndDate)
                                    .MaxAsync(endDate => (DateTime?)endDate, ct);

    }
    }
}
