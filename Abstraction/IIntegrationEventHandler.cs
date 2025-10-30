using EventBus.Base.Events;

namespace EventBus.Base.Abstraction
{
    public interface IIntegrationEventHandler<TIntegraionEvent> where TIntegraionEvent : IntegrationEvent
    {
        Task Handle(TIntegraionEvent @event);
    }
}
