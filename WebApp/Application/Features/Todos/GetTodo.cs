using System.Linq.Expressions;
using Carter;
using FluentValidation;
using Mediator;
using WebApp.Application.Features.Todos.Common.DTOs;
using WebApp.Domain.Entities;
using WebApp.Domain.Exceptions;
using WebApp.Infrastructure.Data.Primary;

namespace WebApp.Application.Features.Todos;

public class GetTodoEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet(
                "/api/todos/{id}",
                async (IMediator mediator, int id, CancellationToken ct) =>
                {
                    var todo = await mediator.Send(new GetTodo.GetTodoQuery(id), ct);
                    return Results.Ok(todo);
                }
            )
            .WithTags("Todos");
    }
}

public static class GetTodo
{
    public record GetTodoQuery(int Id) : IRequest<TodoDto>;

    public class Validator : AbstractValidator<GetTodoQuery>
    {
        public Validator()
        {
            RuleFor(x => x.Id).GreaterThan(0);
        }
    }

    public class Handler(IReplicaRepository<Todo> replicaRepository)
        : IRequestHandler<GetTodoQuery, TodoDto>
    {
        public async ValueTask<TodoDto> Handle(
            GetTodoQuery request,
            CancellationToken cancellationToken
        )
        {
            var todo = await replicaRepository.GetByIdAsync(
                request.Id,
                [t => t.Items],
                cancellationToken
            );

            if (todo is null)
                throw new EntityNotFoundException(nameof(todo), request.Id);

            return todo.ToDto();
        }
    }
}
