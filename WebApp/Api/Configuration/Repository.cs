using WebApp.Infrastructure.Data.Primary;

namespace WebApp.Api.Configuration;

public static class RepositoryConfiguration
{
    public static void ConfigureRepository(this IServiceCollection services)
    {
        services.AddScoped(typeof(IPrimaryRepository<>), typeof(PrimaryRepository<>));
        services.AddScoped(typeof(IReplicaRepository<>), typeof(ReplicaRepository<>));
    }
}
