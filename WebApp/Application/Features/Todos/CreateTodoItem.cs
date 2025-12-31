using Carter;
using FluentValidation;
using Mediator;
using WebApp.Application.Features.Todos.Common.DTOs;
using WebApp.Domain.Entities;
using WebApp.Domain.Exceptions;
using WebApp.Infrastructure.Data.Primary;

namespace WebApp.Application.Features.Todos;

public class CreateTodoItemEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost(
                "/api/todos/{todoId}/item",
                async (
                    int todoId,
                    CreateTodoItem.CreateTodoItemCommand command,
                    IMediator mediator,
                    CancellationToken ct
                ) =>
                {
                    var response = await mediator.Send(command with { TodoId = todoId }, ct);
                    return Results.Created($"/api/todos/{todoId}", response);
                }
            )
            .WithTags("Todos");
    }
}

public static class CreateTodoItem
{
    public record CreateTodoItemCommand(string Description, bool IsCompleted, int TodoId)
        : IRequest<TodoDto>;

    public class Validator : AbstractValidator<CreateTodoItemCommand>
    {
        public Validator()
        {
            RuleFor(x => x.TodoId).GreaterThan(0);
            RuleFor(x => x.Description).NotEmpty().MaximumLength(500);
        }
    }

    public class Handler(IPrimaryRepository<Todo> primaryRepository)
        : IRequestHandler<CreateTodoItemCommand, TodoDto>
    {
        public async ValueTask<TodoDto> Handle(
            CreateTodoItemCommand request,
            CancellationToken cancellationToken
        )
        {
            Todo? todo = await primaryRepository.GetByIdAsync(request.TodoId, cancellationToken);

            if (todo == null)
                throw new EntityNotFoundException(nameof(Todo), request.TodoId);

            todo.AddItem(request.Description, request.IsCompleted);
            await primaryRepository.SaveChangesAsync(cancellationToken);

            return todo.ToDto();
        }
    }
}
