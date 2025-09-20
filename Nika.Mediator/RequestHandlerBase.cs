using Microsoft.Extensions.DependencyInjection;

namespace Nika.Mediator;

public abstract class RequestHandlerBase
{
    protected static THandler GetHandler<THandler>(IServiceProvider serviceProvider)
    {
        THandler? handler = serviceProvider.GetInstance<THandler>();

        if (handler is null)
            throw new InvalidOperationException($"Handler was not found for request of type {typeof(THandler)}. Register your handlers with the container. See the samples in GitHub for examples.");

        return handler;
    }
}

public abstract class RequestHandlerWrapper : RequestHandlerBase
{
    public abstract Task Handle(IRequest request, IServiceProvider serviceProvider, CancellationToken cancellationToken);
}

public abstract class RequestHandlerWrapper<TResponse> : RequestHandlerBase
where TResponse : notnull
{
    public abstract Task<TResponse> Handle(IRequest<TResponse> request, IServiceProvider serviceProvider, CancellationToken cancellationToken);
}

public class RequestHandlerWrapperImpl<TRequest, TResponse> : RequestHandlerWrapper<TResponse>
where TRequest : IRequest<TResponse> where TResponse : notnull
{
    public override Task<TResponse> Handle(IRequest<TResponse> request, IServiceProvider serviceProvider, CancellationToken cancellationToken)
    {
        Task<TResponse> Handler() => GetHandler<IRequestHandler<TRequest, TResponse>>(serviceProvider).Handle((TRequest)request, cancellationToken);

        return serviceProvider
        .GetInstances<IPipelineBehavior<TRequest, TResponse>>()
        .Reverse()
        .Aggregate((RequestHandlerDelegate<TResponse>)Handler, (next, pipeline) => () => pipeline.Handle((TRequest)request, next, cancellationToken))();
    }

}

public class RequestHandlerWrapperImpl<TRequest> : RequestHandlerWrapper where TRequest : IRequest
{
    public override Task Handle(IRequest request, IServiceProvider serviceProvider, CancellationToken cancellationToken)
    {
        Task Handler() => GetHandler<IRequestHandler<TRequest>>(serviceProvider).Handle((TRequest)request, cancellationToken);

        return serviceProvider
        .GetInstances<IPipelineBehavior<TRequest>>()
        .Reverse()
        .Aggregate((RequestHandlerDelegate)Handler, (next, pipeline) => () => pipeline.Handle((TRequest)request, next, cancellationToken))();
    }
}

public abstract class EventHandlerWrapper
{
    public abstract Task Handle(IEvent @event, IServiceProvider serviceProvider, CancellationToken cancellationToken);
}

public class EventHandlerWrapperImpl<TEvent> : EventHandlerWrapper where TEvent : IEvent
{
    public override Task Handle(IEvent @event, IServiceProvider serviceProvider, CancellationToken cancellationToken)
    {
        var handlers = serviceProvider
            .GetInstances<IEventHandler<TEvent>>()
            .ToList();

        return Task.WhenAll(handlers.Select(handler => handler.Handle((TEvent)@event, cancellationToken)));
    }
}

public static class ServiceProviderExtensions
{
    public static T? GetInstance<T>(this IServiceProvider serviceProvider)
        => (T?)serviceProvider.GetService(typeof(T));

    public static IEnumerable<T> GetInstances<T>(this IServiceProvider serviceProvider)
        => (IEnumerable<T>)serviceProvider.GetServices(typeof(T));
}