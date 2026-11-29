using exam_system.Domain.Common;

namespace exam_system.Persistence.DataAccess;

public interface IUnitOfWork : IAsyncDisposable
{
    IGenericRepository<TEntity> Repository<TEntity>() where TEntity : BaseEntity<Guid>;
    Task<int> CompleteAsync();
}
