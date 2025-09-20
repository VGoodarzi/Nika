namespace Nika.Mediator;

public interface IEventHandler<in TEvent> where TEvent : IEvent
{
    Task Handle(TEvent request, CancellationToken cancellationToken);
}