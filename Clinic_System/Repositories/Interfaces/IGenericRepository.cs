
using Clinic_System.Entities;

namespace Clinic_System.Repositories.Interfaces
{
    public interface IGenericRepository<TEntity, TKey>
        where TEntity : BaseEntity<TKey>
    {
        Task<IEnumerable<TEntity>> GetAllAsync(
            CancellationToken ct = default);

        Task<TEntity?> GetByIdAsync(
            TKey id,
            CancellationToken ct = default);

        Task AddAsync(
            TEntity entity,
            CancellationToken ct = default);

        Task UpdateAsync(
            TKey id,
            TEntity entity,
            CancellationToken ct = default);

        Task DeleteAsync(
            TKey id,
            CancellationToken ct = default);

        Task UpdateStatuesAsync(
            TKey id,
            TEntity entity,
            CancellationToken ct = default);
    }
}
