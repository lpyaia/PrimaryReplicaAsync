using Microsoft.EntityFrameworkCore;
using WebApp.Application.Configuration;
using WebApp.Infrastructure.Data.Primary;

namespace WebApp.Api.Configuration;

public static class DatabaseConfiguration
{
    public static void ConfigureDatabase(
        this IServiceCollection services,
        ConfigurationManager config
    )
    {
        services.Configure<DatabasesConfig>(config.GetSection("Databases"));

        services.AddDbContext<PrimaryDbContext>(options =>
        {
            options.UseNpgsql(config.GetValue<string>("Databases:Primary"));
        });
    }
}
