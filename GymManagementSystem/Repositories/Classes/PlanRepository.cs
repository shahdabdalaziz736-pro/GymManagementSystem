using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Classes
{
    public class PlanRepository : GenericRepository<Plan>, IPlanRepository
    {
        public PlanRepository(GymDbContext dbContext, ILogger<GenericRepository<Plan>> logger) : base(dbContext, logger)
        {
        }

        public async Task<IEnumerable<Plan>> GetAllAsync(Expression<Func<Plan, bool>>? predicate = null, CancellationToken ct = default)
        {
            if (predicate is not null)
                return await _dbContext.Plans.AsNoTracking().Where(predicate).ToListAsync(ct);

            return await _dbContext.Plans.AsNoTracking().ToListAsync(ct);
        }
    }
}
