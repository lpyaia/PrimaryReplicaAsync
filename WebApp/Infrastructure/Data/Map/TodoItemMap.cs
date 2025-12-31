using Microsoft.EntityFrameworkCore;
using WebApp.Domain.Entities;

namespace WebApp.Infrastructure.Data.Map;

public class TodoItemMap : BaseEntityMap<TodoItem>
{
    private TodoItemMap(ModelBuilder builder)
        : base(builder) { }

    protected override void Map()
    {
        Builder.Entity<TodoItem>().Property(p => p.Description).IsRequired().HasMaxLength(500);

        Builder.Entity<TodoItem>().Property(p => p.IsCompleted).IsRequired();

        Builder.Entity<TodoItem>().Property(p => p.CompletedAt).IsRequired(false);

        Builder.Entity<TodoItem>().Property(p => p.TodoId).IsRequired();

        Builder
            .Entity<TodoItem>()
            .HasOne(p => p.Todo)
            .WithMany(p => p.Items)
            .HasForeignKey(p => p.TodoId);

        base.Map();
    }

    public static void Map(ModelBuilder builder)
    {
        new TodoItemMap(builder).Map();
    }
}
