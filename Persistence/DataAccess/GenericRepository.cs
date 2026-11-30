using exam_system.Domain.Common;
using exam_system.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Persistence.DataAccess;

public sealed class GenericRepository<TEntity> : IGenericRepository<TEntity>
    where TEntity : SoftDeletableEntity
{
    private readonly DbSet<TEntity> _entities;

    public GenericRepository(AppDbContext dbContext)
    {
        _entities = dbContext.Set<TEntity>();
    }

    public async Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await GetByIdAsync(new object[] { id },cancellationToken);
    }

    public IQueryable<TEntity> GetAllAsync(bool withNoTracking = true, CancellationToken cancellationToken = default)
    {
        var query = _entities.AsQueryable();
        if (withNoTracking)
            query = query.AsNoTracking();

        return query;
    }

    public async Task AddAsync(TEntity entity, CancellationToken cancellationToken = default) =>
       await _entities.AddAsync(entity, cancellationToken);

    public void Update(TEntity entity)
    {
        entity.UpdatedAt = DateTime.UtcNow;
        _entities.Update(entity);
    }
    public void Delete(TEntity entity)
    {
        var now = DateTime.UtcNow;

        entity.IsDeleted = true;
        entity.DeletedAt = now;
        entity.UpdatedAt = now;

        _entities.Update(entity);
    }
    public async Task<TEntity?> GetByIdAsync(object[] keyValues,CancellationToken cancellationToken = default)
    {
        var entity = await _entities.FindAsync(keyValues,cancellationToken);

        return entity is null || entity.IsDeleted? null :entity;
    }
}
