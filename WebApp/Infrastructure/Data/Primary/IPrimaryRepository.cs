using System.Linq.Expressions;
using WebApp.Domain.Entities;

namespace WebApp.Infrastructure.Data.Primary;

public interface IPrimaryRepository<T>
    where T : BaseDomainEntity
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);

    Task AddAsync(T data, CancellationToken cancellationToken);

    Task AddRangeAsync(List<T> data, CancellationToken cancellationToken);

    Task Delete(T data, CancellationToken cancellationToken);

    Task UpdateAsync(T data, CancellationToken cancellationToken);

    Task<List<T>> GetAllAsync(CancellationToken cancellationToken);

    Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<T?> GetByIdAsync(
        int id,
        Expression<Func<T, object>>[] includes,
        CancellationToken cancellationToken
    );
}
