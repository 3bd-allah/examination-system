using exam_system.Domain.Common;
using exam_system.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Persistence.DataAccess;

public sealed class GenericRepository<TEntity> : IGenericRepository<TEntity>
    where TEntity : BaseEntity<Guid>
{
    private readonly DbSet<TEntity> _entities;

    public GenericRepository(AppDbContext dbContext)
    {
        _entities = dbContext.Set<TEntity>();
    }

    public async Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await _entities.FindAsync(id);

    public IQueryable<TEntity> GetAllAsync(bool withNoTracking = true, CancellationToken cancellationToken = default)
    {
        var query = _entities.AsQueryable();
        if (withNoTracking)
            query = query.AsNoTracking();

        return query;
    }

    public async Task AddAsync(TEntity entity, CancellationToken cancellationToken = default) =>
       await _entities.AddAsync(entity, cancellationToken);

    public void Update(TEntity entity) => _entities.Update(entity);

    public void Delete(TEntity entity)
    {
        entity.IsDeleted = true;
        _entities.Update(entity);
    }
}
