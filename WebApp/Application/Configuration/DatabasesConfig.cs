namespace WebApp.Application.Configuration;

public class DatabasesConfig
{
    public string Primary { get; set; } = default!;

    public string[] Replicas { get; set; } = default!;
}
