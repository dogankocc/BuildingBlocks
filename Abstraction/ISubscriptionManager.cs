using EventBus.Base.Events;
using EventBus.Base.Models;

namespace EventBus.Base.Abstraction
{
    public interface ISubscriptionManager
    {
        bool IsEmpty { get; }

        event EventHandler<string> OnEventRemoved;

        void AddSubscription<GI, GIEH>() where GI : IntegrationEvent where GIEH : IIntegrationEventHandler<GI>;
        void RemoveSubscription<GI, GIEH>() where GI : IntegrationEvent where GIEH : IIntegrationEventHandler<GI>;
        bool HasSubscriptionsForEvent<GI>(string eventName) where GI : IntegrationEvent;
        bool HasSubscriptionsForEvent(string eventName);
        Type GetEventTypeByName(string eventName);
        void Clear();
        IEnumerable<SubscriptionInfo> GetHandlersForEvent<GI>() where GI : IntegrationEvent;
        IEnumerable<SubscriptionInfo> GetHandlersForEvent(string eventName);
        string GetEventKey<GI>();
    }
}
