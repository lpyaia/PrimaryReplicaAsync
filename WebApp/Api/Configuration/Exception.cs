using WebApp.Api.Exceptions;

namespace WebApp.Api.Configuration;

public static class ExceptionConfiguration
{
    public static void ConfigureExceptions(this IServiceCollection services)
    {
        services.AddExceptionHandler<CustomExceptionHandler>();
        services.AddProblemDetails();
    }
}
