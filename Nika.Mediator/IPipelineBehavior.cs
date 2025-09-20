namespace Nika.Mediator;

public interface IPipelineBehavior;

public interface IPipelineBehavior<in TRequest> : IPipelineBehavior where TRequest : IRequest
{
    Task Handle(TRequest request, RequestHandlerDelegate next, CancellationToken cancellationToken);
}

public interface IPipelineBehavior<in TRequest, TResponse>  : IPipelineBehavior where TRequest : IRequest<TResponse> where TResponse : notnull
{
    Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken);
}


