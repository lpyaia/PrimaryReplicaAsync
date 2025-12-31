using WebApp.Application.Behaviors;
using WebApp.Application.Features.Todos;

namespace WebApp.Api.Configuration;

public static class MediatorConfiguration
{
    public static void ConfigureMediator(this IServiceCollection services)
    {
        services.AddMediator(options =>
        {
            options.Assemblies = [typeof(CreateTodo.CreateTodoCommand)];
            options.ServiceLifetime = ServiceLifetime.Scoped;
            options.PipelineBehaviors =
            [
                typeof(ValidationBehavior<,>),
                typeof(PerformanceBehavior<,>),
                typeof(LoggingBehavior<,>),
            ];
        });
    }
}
