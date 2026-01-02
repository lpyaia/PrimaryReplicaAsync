using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using WebApp.Domain.Entities;
using WebApp.Infrastructure.Data.Replica;

namespace WebApp.Infrastructure.Data.Primary;

public class ReplicaRepository<T> : IReplicaRepository<T>
    where T : BaseDomainEntity
{
    private ReplicaDbContext _replica;

    public ReplicaRepository(ReplicaDbContext replica)
    {
        _replica = replica;
    }

    public async Task<List<T>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _replica.Set<T>().AsNoTracking().ToListAsync(cancellationToken);
    }

    public async Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await _replica
            .Set<T>()
            .AsNoTracking()
            .SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<T?> GetByIdAsync(
        int id,
        Expression<Func<T, object>>[] includes,
        CancellationToken cancellationToken
    )
    {
        IQueryable<T> query = _replica.Set<T>();

        foreach (var include in includes)
        {
            query = query.Include(include);
        }

        return await query.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }
}
