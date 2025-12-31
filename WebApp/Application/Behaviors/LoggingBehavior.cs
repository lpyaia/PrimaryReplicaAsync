using Mediator;

namespace WebApp.Application.Behaviors;

public sealed class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IMessage
{
    private readonly ILogger<LoggingBehavior<TRequest, TResponse>> _logger;

    public LoggingBehavior(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    {
        _logger = logger;
    }

    public async ValueTask<TResponse> Handle(
        TRequest request,
        MessageHandlerDelegate<TRequest, TResponse> next,
        CancellationToken cancellationToken
    )
    {
        string? name = typeof(TRequest).FullName;

        // Pre-processing
        _logger.LogInformation($"Handling {name}");

        var response = await next(request, cancellationToken);

        // Post-processing
        _logger.LogInformation($"Handled {name}");

        return response;
    }
}
