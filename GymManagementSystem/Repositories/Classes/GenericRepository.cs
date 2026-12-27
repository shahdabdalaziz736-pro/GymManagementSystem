using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Classes
{
    public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
    {
        protected readonly GymDbContext _dbContext;
        protected readonly ILogger<GenericRepository<T>> _logger;

        public GenericRepository(GymDbContext dbContext, ILogger<GenericRepository<T>> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        public async Task<IEnumerable<T>> GetAllAsync(CancellationToken ct = default)
        {
            return await _dbContext.Set<T>().AsNoTracking().ToListAsync(ct);
        }

        public async Task<T?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Set<T>().FindAsync(new object[] { id }, ct);
        }

        public async Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default)
        {
            return await _dbContext.Set<T>().AnyAsync(predicate, ct);
        }

        public async Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate, bool tracking, CancellationToken ct = default)
        {
            IQueryable<T> query = tracking
                ? _dbContext.Set<T>()
                : _dbContext.Set<T>().AsNoTracking();

            return await query.FirstOrDefaultAsync(predicate, ct);
        }

        public async Task<int> AddAsync(T entity, CancellationToken ct = default)
        {
            _dbContext.Set<T>().Add(entity);
            return await SaveAsync(ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await SaveAsync(ct);
        }

        public async Task<int> DeleteAsync(T entity, CancellationToken ct = default)
        {
            _dbContext.Set<T>().Remove(entity);
            return await SaveAsync(ct);
        }

        public async Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken ct = default)
        {
            if (predicate is not null)
                return await _dbContext.Set<T>().CountAsync(predicate, ct);

            return await _dbContext.Set<T>().CountAsync(ct);
        }

        private async Task<int> SaveAsync(CancellationToken ct = default)
        {
            try
            {
                return await _dbContext.SaveChangesAsync(ct);
            }

            catch (DbUpdateException ex) when (ex is not DbUpdateConcurrencyException)
            {
                _logger.LogError(ex, "Database update failed for {Entity}", typeof(T).Name);
                return 0;
            }
        }
    }
}
