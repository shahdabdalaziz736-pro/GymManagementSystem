using GymManagementSystem.Entities;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Interfaces
{
    public interface ITrainerRepository
    {
        Task<IEnumerable<Trainer>> GetAllAsync(CancellationToken ct = default);
        Task<bool> AnyAsync(Expression<Func<Trainer, bool>> predicate, CancellationToken ct = default);
        Task<int> AddAsync(Trainer trainer, CancellationToken ct = default);
        Task<Trainer?> FirstOrDefaultAsync(Expression<Func<Trainer, bool>> predicate, bool tracking, CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct = default);
        Task<int> DeleteAsync(Trainer trainer, CancellationToken ct = default);
    }
}
