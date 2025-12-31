using WebApp.Domain.Entities;

namespace WebApp.Application.Features.Todos.Common.DTOs;

public record TodoDto(int Id, int UserId, string Title, string? Description, List<ItemDto> Items);

public static class TodoConverter
{
    public static TodoDto ToDto(this Todo domain)
    {
        return new TodoDto(
            domain.Id,
            domain.UserId,
            domain.Title,
            domain.Description,
            domain
                .Items.Select(item => new ItemDto(item.Id, item.Description, item.IsCompleted))
                .ToList()
        );
    }

    public static Todo ToDomain(this TodoDto dto)
    {
        return new Todo(dto.Id, dto.Title, dto.Description, dto.UserId);
    }
}
