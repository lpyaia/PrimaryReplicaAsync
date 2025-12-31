namespace WebApp.Domain.Entities;

public class User : BaseDomainEntity
{
    public string FirstName { get; set; } = default!;

    public string LastName { get; set; } = default!;

    public string Email { get; set; } = default!;

    public DateTime LastLogin { get; set; } = default!;

    public bool IsActive { get; set; } = default!;

    public string Password { get; set; } = default!;
}
