using System.Diagnostics;
using Mediator;

namespace WebApp.Application.Behaviors;

public sealed class PerformanceBehavior<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IMessage
{
    private readonly ILogger<PerformanceBehavior<TRequest, TResponse>> _logger;

    public PerformanceBehavior(ILogger<PerformanceBehavior<TRequest, TResponse>> logger)
    {
        _logger = logger;
    }

    public async ValueTask<TResponse> Handle(
        TRequest request,
        MessageHandlerDelegate<TRequest, TResponse> next,
        CancellationToken cancellationToken
    )
    {
        var name = typeof(TRequest).FullName;
        var stopwatch = Stopwatch.StartNew();

        try
        {
            return await next(request, cancellationToken);
        }
        finally
        {
            stopwatch.Stop();
            _logger.LogInformation(
                "Handled {Request} in {Elapsed} ms",
                name,
                stopwatch.ElapsedMilliseconds
            );
        }
    }
}
