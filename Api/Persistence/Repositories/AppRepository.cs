namespace QuickBite.Api.Persistence.Repositories;

/// <summary>Provides query, persistence, and transaction operations to application services.</summary>
public interface IAppRepository
{
    IQueryable<T> Query<T>(bool tracking = false) where T : BaseEntity;
    Task AddAsync<T>(T entity, CancellationToken ct = default) where T : BaseEntity;
    void Add<T>(T entity) where T : BaseEntity;
    void RemoveRange<T>(IEnumerable<T> entities) where T : BaseEntity;
    Task<int> SaveChangesAsync(CancellationToken ct = default);
    Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken ct = default);
}
/// <summary>Implements application repository operations using EF Core.</summary>
public class AppRepository(AppDbContext db) : IAppRepository
{
    public IQueryable<T> Query<T>(bool tracking = false) where T : BaseEntity
    {
        var entities = db.Set<T>();
        if (tracking)
        {
            return entities;
        }

        return entities.AsNoTracking();
    }

    public async Task AddAsync<T>(T entity, CancellationToken ct = default) where T : BaseEntity
    {
        await db.Set<T>().AddAsync(entity, ct);
    }

    public void Add<T>(T entity) where T : BaseEntity
    {
        db.Set<T>().Add(entity);
    }

    public void RemoveRange<T>(IEnumerable<T> entities) where T : BaseEntity
    {
        db.Set<T>().RemoveRange(entities);
    }

    public Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        return db.SaveChangesAsync(ct);
    }

    public Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken ct = default)
    {
        return db.Database.BeginTransactionAsync(ct);
    }
}
