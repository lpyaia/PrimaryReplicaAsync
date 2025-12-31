using Microsoft.EntityFrameworkCore;

namespace WebApp.Infrastructure.Data.Replica;

public class ReplicaDbContext : DbContext
{
    public ReplicaDbContext(DbContextOptions options) : base(options)
    {
    }
}
