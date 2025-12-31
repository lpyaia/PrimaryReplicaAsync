using Microsoft.EntityFrameworkCore;
using WebApp.Domain.Entities;

namespace WebApp.Infrastructure.Data.Map;

public class BaseEntityMap<T>(ModelBuilder builder)
    where T : BaseDomainEntity
{
    protected ModelBuilder Builder { get; } = builder;

    protected virtual void Map()
    {
        Builder.Entity<T>().HasKey(p => p.Id);
        Builder.Entity<T>().Property(p => p.Id).UseIdentityColumn();

        Builder.Entity<T>().Property(p => p.CreatedAt).IsRequired();
        Builder.Entity<T>().Property(p => p.UpdatedAt).IsRequired(false);
    }
}
