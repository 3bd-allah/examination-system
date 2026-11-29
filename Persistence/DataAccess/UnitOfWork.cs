using exam_system.Persistence.Context;

namespace exam_system.Persistence.DataAccess;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _dbContext;


    public UnitOfWork(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    public Task<int> CompleteAsync() => _dbContext.SaveChangesAsync();

    public ValueTask DisposeAsync() => _dbContext.DisposeAsync();
}
