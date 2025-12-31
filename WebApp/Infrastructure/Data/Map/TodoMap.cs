using Microsoft.EntityFrameworkCore;
using WebApp.Domain.Entities;

namespace WebApp.Infrastructure.Data.Map;

public class TodoMap : BaseEntityMap<Todo>
{
    private TodoMap(ModelBuilder builder)
        : base(builder) { }

    protected override void Map()
    {
        Builder.Entity<Todo>().Property(p => p.Title).IsRequired().HasMaxLength(200);

        Builder.Entity<Todo>().Property(p => p.Description).HasMaxLength(1000);

        Builder.Entity<Todo>().Property(p => p.UserId).IsRequired();

        Builder.Entity<Todo>().HasOne(p => p.User).WithMany().HasForeignKey(p => p.UserId);

        base.Map();
    }

    public static void Map(ModelBuilder builder)
    {
        new TodoMap(builder).Map();
    }
}
