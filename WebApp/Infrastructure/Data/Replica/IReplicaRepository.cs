using System.Linq.Expressions;
using WebApp.Domain.Entities;

namespace WebApp.Infrastructure.Data.Primary;

public interface IReplicaRepository<T>
    where T : BaseDomainEntity
{
    Task<List<T>> GetAllAsync(CancellationToken cancellationToken);

    Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<T?> GetByIdAsync(
        int id,
        Expression<Func<T, object>>[] includes,
        CancellationToken cancellationToken
    );
}
