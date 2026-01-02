using Microsoft.EntityFrameworkCore;
using WebApp.Infrastructure.Data.Map;

namespace WebApp.Infrastructure.Data.Replica;

public class ReplicaDbContext : DbContext
{
    private readonly ILogger<ReplicaDbContext> _log;

    public ReplicaDbContext(
        DbContextOptions<ReplicaDbContext> options,
        ILogger<ReplicaDbContext> log
    )
        : base(options)
    {
        _log = log;
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        UserMap.Map(modelBuilder);
        TodoMap.Map(modelBuilder);
        TodoItemMap.Map(modelBuilder);

        base.OnModelCreating(modelBuilder);
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.LogTo(s => _log.LogInformation(s)).EnableSensitiveDataLogging();

        base.OnConfiguring(optionsBuilder);
    }
}
