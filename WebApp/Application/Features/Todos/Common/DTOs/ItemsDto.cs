using WebApp.Domain.Entities;

namespace WebApp.Application.Features.Todos.Common.DTOs;

public record ItemDto(int Id, string Description, bool IsCompleted);

public static class ItemsConverter
{
    public static ItemDto ToDto(this TodoItem domain)
    {
        return new ItemDto(domain.Id, domain.Description, domain.IsCompleted);
    }
}
