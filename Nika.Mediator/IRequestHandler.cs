namespace Nika.Mediator;

public interface IRequestHandler<in TRequest> where TRequest : IRequest
{
    Task Handle(TRequest request, CancellationToken cancellationToken);
}

public interface IRequestHandler<in TRequest, TResponse> where TRequest : IRequest<TResponse> where TResponse : notnull
{
    Task<TResponse> Handle(TRequest request, CancellationToken cancellationToken);
}