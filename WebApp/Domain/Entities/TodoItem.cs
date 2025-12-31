namespace WebApp.Domain.Entities;

public class TodoItem : BaseDomainEntity
{
    public int TodoId { get; }
    public Todo Todo { get; } = default!;

    public string Description { get; internal set; }

    public DateTime? CompletedAt { get; internal set; }

    public bool IsCompleted { get; internal set; }

    internal TodoItem(Todo todo, string description, bool isCompleted)
    {
        Todo = todo;
        Description = description;
        IsCompleted = isCompleted;
    }

    private TodoItem() { } // EF Constructor
}
