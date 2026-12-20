
using Clinic_System.DbContexts;
using Clinic_System.Entities;
using Clinic_System.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Clinic_System.Repositories.Classes
{
    public class Genericrepository<TEntity, TKey>
        : IGenericRepository<TEntity, TKey>
        where TEntity : BaseEntity<TKey>
    {
        private readonly ClinicDbContext _context;
        private readonly DbSet<TEntity> _dbSet;

        public Genericrepository(ClinicDbContext context)
        {
            _context = context;
            _dbSet = context.Set<TEntity>();
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync(
            CancellationToken ct = default)
        {
            return await _dbSet
                .AsNoTracking()
                .ToListAsync(ct);
        }

        public async Task<TEntity?> GetByIdAsync(
            TKey id,
            CancellationToken ct = default)
        {
            return await _dbSet.FindAsync(
                new object?[] { id }, ct);
        }

        public async Task AddAsync(
            TEntity entity,
            CancellationToken ct = default)
        {
            await _dbSet.AddAsync(entity, ct);
            await _context.SaveChangesAsync(ct);
        }

        public async Task DeleteAsync(
            TKey id,
            CancellationToken ct = default)
        {
            var entity = await GetByIdAsync(id, ct);

            if (entity == null)
                return;

            _dbSet.Remove(entity);
            await _context.SaveChangesAsync(ct);
        }

        public async Task UpdateAsync(
            TKey id,
            TEntity entity,
            CancellationToken ct = default)
        {
            var existingEntity = await GetByIdAsync(id, ct);

            if (existingEntity == null)
                return;

            _context.Entry(existingEntity)
                .CurrentValues.SetValues(entity);

            await _context.SaveChangesAsync(ct);
        }

        public async Task UpdateStatuesAsync(
            TKey id,
            TEntity entity,
            CancellationToken ct = default)
        {
            var existingEntity = await GetByIdAsync(id, ct);

            if (existingEntity == null)
                return;

            _context.Entry(existingEntity)
                .CurrentValues.SetValues(entity);

            await _context.SaveChangesAsync(ct);
        }

        public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default)
        {
         return await _dbSet.AnyAsync(predicate, ct);

        }
    }
}
