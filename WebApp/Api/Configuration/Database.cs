using Microsoft.EntityFrameworkCore;
using WebApp.Application.Configuration;
using WebApp.Infrastructure.Data.Primary;
using WebApp.Infrastructure.Data.Replica;

namespace WebApp.Api.Configuration;

public static class DatabaseConfiguration
{
    public static void ConfigureDatabase(
        this IServiceCollection services,
        ConfigurationManager config
    )
    {
        var replicas = config.GetSection("Databases:Replicas").Get<string[]>();

        services.Configure<DatabasesConfig>(config.GetSection("Databases"));

        services.AddDbContext<PrimaryDbContext>(options =>
        {
            options.UseNpgsql(config.GetValue<string>("Databases:Primary"));
        });

        services.AddDbContext<ReplicaDbContext>(options =>
        {
            options.UseNpgsql(replicas[0]!);
        });
    }
}
