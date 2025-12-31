using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using WebApp.Domain.Entities;

namespace WebApp.Infrastructure.Data.Primary;

public class PrimaryRepository<T> : IPrimaryRepository<T>
    where T : BaseDomainEntity
{
    private readonly PrimaryDbContext _primary;

    public PrimaryRepository(PrimaryDbContext primaryDbContext)
    {
        _primary = primaryDbContext;
    }

    public async Task AddAsync(T data, CancellationToken cancellationToken)
    {
        await _primary.AddAsync(data, cancellationToken);
    }

    public async Task AddRangeAsync(List<T> data, CancellationToken cancellationToken)
    {
        await _primary.AddRangeAsync(data, cancellationToken);
    }

    public async Task Delete(T data, CancellationToken cancellationToken)
    {
        _primary.Remove(data);

        await Task.CompletedTask;
    }

    public async Task<List<T>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _primary.Set<T>().ToListAsync(cancellationToken);
    }

    public async Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await _primary.Set<T>().FindAsync(id, cancellationToken);
    }

    public async Task<T?> GetByIdAsync(
        int id,
        Expression<Func<T, object>>[] includes,
        CancellationToken cancellationToken
    )
    {
        IQueryable<T> query = _primary.Set<T>();

        foreach (var include in includes)
        {
            query = query.Include(include);
        }

        return await query.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken)
    {
        return await _primary.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(T data, CancellationToken cancellationToken)
    {
        _primary.Update(data);
        await Task.CompletedTask;
    }
}
