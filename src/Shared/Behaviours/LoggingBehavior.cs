using MediatR;
using Serilog;

namespace Shared.Behaviours;

public class LoggingBehavior<TRequest, TResponse>(ILogger logger) : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
    where TResponse : new()
{
    public Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        logger.Information("Deneme Handling request {@Request}", request);
        var response = next(cancellationToken);
        logger.Information("Deneme Handled request {@Request}", request);
        return response;
    }
}