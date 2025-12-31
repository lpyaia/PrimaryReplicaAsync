using FluentValidation;
using WebApp.Application.Features.Todos;

namespace WebApp.Api.Configuration;

public static class FluentValidationConfiguration
{
    public static void ConfigureFluentValidation(this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining<CreateTodoItem.Validator>();
    }
}
