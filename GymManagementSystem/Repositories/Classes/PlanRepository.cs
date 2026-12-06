using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;

namespace GymManagementSystem.Repositories.Classes
{
    public class PlanRepository : GenericRepository<Plan>, IPlanRepository
    {
       
        public PlanRepository(GymDbContext dbContext) : base(dbContext)
        {
        }
    }
}
