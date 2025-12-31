namespace WebApp.Domain.Entities;

public class Todo : BaseDomainEntity
{
    public string Title { get; private set; }

    public string? Description { get; private set; }

    public int UserId { get; private set; }
    public User User { get; set; } = default!;

    public List<TodoItem> Items { get; private set; }

    public Todo(string title, string? description, int userId)
    {
        Title = title;
        Description = description;
        UserId = userId;
        Items = [];
    }

    public Todo(int id, string title, string? description, int userId)
        : this(title, description, userId)
    {
        Id = id;
    }

    public void AddItem(string description, bool isCompleted)
    {
        Items.Add(new TodoItem(this, description, isCompleted));
    }
}
