using System.Collections.Concurrent;

namespace Nika.Mediator;

internal class MediatorImpl(IServiceProvider serviceProvider) : IMediator
{
    private static readonly ConcurrentDictionary<Type, RequestHandlerBase> RequestHandlers = new();
    private static readonly ConcurrentDictionary<Type, EventHandlerWrapper> NotificationHandlers = new();

    public Task Send<TRequest>(in TRequest request, CancellationToken cancellationToken) where TRequest : IRequest
    {
        ArgumentNullException.ThrowIfNull(request, request.GetType().Name);

        var handler = (RequestHandlerWrapper)RequestHandlers.GetOrAdd(request.GetType(),
        static t => (RequestHandlerWrapper)(Activator.CreateInstance(typeof(RequestHandlerWrapperImpl<>).MakeGenericType(t))
                                            ?? throw new InvalidOperationException($"Could not create wrapper type for {t}")));

        return handler.Handle(request, serviceProvider, cancellationToken);
    }

    public Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken) where TResponse : notnull
    {
        ArgumentNullException.ThrowIfNull(request, request.GetType().Name);

        var handler = (RequestHandlerWrapper<TResponse>)RequestHandlers.GetOrAdd(request.GetType(),
        static t => (RequestHandlerWrapper<TResponse>)(Activator.CreateInstance(typeof(RequestHandlerWrapperImpl<,>).MakeGenericType(t, typeof(TResponse))) 
                                                       ?? throw new InvalidOperationException($"Could not create wrapper type for {t}")));


        return handler.Handle(request, serviceProvider, cancellationToken);
    }

    public Task Publish<TEvent>(TEvent @event, CancellationToken cancellationToken) where TEvent : IEvent
    {
        ArgumentNullException.ThrowIfNull(@event, @event.GetType().Name);

        var handler = NotificationHandlers.GetOrAdd(@event.GetType(), static eventType =>
        {
            var wrapperType = typeof(EventHandlerWrapperImpl<>).MakeGenericType(eventType);
            var wrapper = Activator.CreateInstance(wrapperType) ?? throw new InvalidOperationException($"Could not create wrapper for type {eventType}");
            return (EventHandlerWrapper)wrapper;
        });

        return handler.Handle(@event, serviceProvider, cancellationToken);
    }
}


