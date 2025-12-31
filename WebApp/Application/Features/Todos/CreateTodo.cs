using Carter;
using FluentValidation;
using Mediator;
using WebApp.Domain.Entities;
using WebApp.Infrastructure.Data.Primary;

namespace WebApp.Application.Features.Todos;

public class CreateTodoEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost(
                "/api/todos",
                async (
                    CreateTodo.CreateTodoCommand cmd,
                    IMediator mediator,
                    CancellationToken ct
                ) =>
                {
                    var todo = await mediator.Send(cmd, ct);
                    return Results.Created($"/api/todos/{todo.Id}", todo);
                }
            )
            .WithTags("Todos");
    }
}

public static class CreateTodo
{
    public record CreateTodoCommand(int UserId, string Title, string? Description)
        : IRequest<CreatedTodoDto>;

    public record CreatedTodoDto(
        int Id,
        int UserId,
        string Title,
        string? Description,
        DateTime CreatedAt
    );

    public class Validator : AbstractValidator<CreateTodoCommand>
    {
        public Validator()
        {
            RuleFor(x => x.UserId).NotEmpty();
            RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
            RuleFor(x => x.Description).MaximumLength(1000);
        }
    }

    internal sealed class Handler : IRequestHandler<CreateTodoCommand, CreatedTodoDto>
    {
        private readonly IPrimaryRepository<Todo> _primaryRepo;

        public Handler(IPrimaryRepository<Todo> dbRepo)
        {
            _primaryRepo = dbRepo;
        }

        public async ValueTask<CreatedTodoDto> Handle(
            CreateTodoCommand request,
            CancellationToken cancellationToken
        )
        {
            var todo = new Todo(request.Title, request.Description, request.UserId);

            await _primaryRepo.AddAsync(todo, cancellationToken);
            await _primaryRepo.SaveChangesAsync(cancellationToken);

            return new CreatedTodoDto(
                todo.Id,
                todo.UserId,
                todo.Title,
                todo.Description,
                todo.CreatedAt
            );
        }
    }
}
