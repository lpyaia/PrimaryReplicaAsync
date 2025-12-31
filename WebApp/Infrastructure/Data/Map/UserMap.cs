using Microsoft.EntityFrameworkCore;
using WebApp.Domain.Entities;

namespace WebApp.Infrastructure.Data.Map;

public sealed class UserMap : BaseEntityMap<User>
{
    private UserMap(ModelBuilder builder)
        : base(builder) { }

    protected override void Map()
    {
        Builder.Entity<User>().Property(p => p.FirstName).IsRequired().HasMaxLength(100);
        Builder.Entity<User>().Property(p => p.LastName).IsRequired().HasMaxLength(200);
        Builder.Entity<User>().Property(p => p.Email).IsRequired().HasMaxLength(250);
        Builder.Entity<User>().Property(p => p.LastLogin).IsRequired();
        Builder.Entity<User>().Property(p => p.IsActive).IsRequired();
        Builder.Entity<User>().Property(p => p.Password).IsRequired().HasMaxLength(5000);

        base.Map();
    }

    public static void Map(ModelBuilder modelBuilder)
    {
        new UserMap(modelBuilder).Map();
    }
}
