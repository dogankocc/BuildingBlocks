using EventBus.Base.Events;

namespace EventBus.Base.Abstraction
{
    public interface IEventBus
    {
        void Publish(IntegrationEvent @event);

        void Subscribe<GE, GEH>()
            where GE : IntegrationEvent
            where GEH : IIntegrationEventHandler<GE>;

        void UnSubscribe<GE, GEH>()
            where GE : IntegrationEvent
            where GEH : IIntegrationEventHandler<GE>;
    }
}
