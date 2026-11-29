using exam_system.Domain.Common;

namespace exam_system.Persistence.DataAccess;

public interface IGenericRepository<TEntity> where TEntity : BaseEntity<Guid>
{
    Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    IQueryable<TEntity> GetAllAsync(bool withNoTracking = true, CancellationToken cancellationToken = default);
    Task AddAsync(TEntity entity, CancellationToken cancellationToken = default);
    void Update(TEntity entity);
    void Delete(TEntity entity);
}
