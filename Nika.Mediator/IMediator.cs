namespace Nika.Mediator;

public interface IMediator
{
    Task Send<TRequest>(in TRequest request, CancellationToken cancellationToken) where TRequest : IRequest;
    Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken) where TResponse : notnull;
    Task Publish<TEvent>(TEvent @event, CancellationToken cancellationToken) where TEvent : IEvent;
}