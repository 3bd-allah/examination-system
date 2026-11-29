using exam_system.Domain.Common;
using exam_system.Persistence.Context;

namespace exam_system.Persistence.DataAccess;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _dbContext;
    private readonly Dictionary<Type, object> _repositories = new();

    public UnitOfWork(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public IGenericRepository<TEntity> Repository<TEntity>() where TEntity : BaseEntity<Guid>
    {
        var entityType = typeof(TEntity);
        if (!_repositories.TryGetValue(entityType, out var repository))
        {
            repository = new GenericRepository<TEntity>(_dbContext);
            _repositories.Add(entityType, repository);
        }

        return (IGenericRepository<TEntity>)repository;
    }

    public Task<int> CompleteAsync() => _dbContext.SaveChangesAsync();

    public ValueTask DisposeAsync() => _dbContext.DisposeAsync();
}
