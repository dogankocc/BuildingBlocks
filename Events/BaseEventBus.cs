using EventBus.Base.Abstraction;
using EventBus.Base.Config;
using EventBus.Base.SubManagers;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;

namespace EventBus.Base.Events
{
    public abstract class BaseEventBus : IEventBus
    {
        public readonly IServiceProvider ServiceProvider;
        public readonly ISubscriptionManager SubscriptionManager;
        private EventBusConfig eventBusConfig;

        public BaseEventBus(EventBusConfig config, IServiceProvider serviceProvider)
        {
            eventBusConfig = config;
            ServiceProvider = serviceProvider;
            SubscriptionManager = new InMemoryEventBusManager(ProcessEventName);
        }

        public virtual string ProcessEventName(string eventName)
        {
            if (eventBusConfig.DeleteEventPrefix)
                eventName = eventName.TrimStart(eventBusConfig.EventNamePrefix.ToArray());

            if (eventBusConfig.DeleteEventSuffix)
                eventName = eventName.TrimEnd(eventBusConfig.EventNameSuffix.ToArray());

            return eventName;
        }

        public virtual string GetSubName(string eventName)
        {
            return $"{eventBusConfig.SubscriberClientAppName ?? ("SubscriberClientAppName is NULL")}.{ProcessEventName(eventName)}";
        }

        public virtual void Dispose()
        {
            GC.SuppressFinalize(this);
        }
        public abstract void Publish(IntegrationEvent @event);

        public abstract void Subscribe<GE, GEH>()
            where GE : IntegrationEvent
            where GEH : IIntegrationEventHandler<GE>;

        public abstract void UnSubscribe<GE, GEH>()
            where GE : IntegrationEvent
            where GEH : IIntegrationEventHandler<GE>;

        public async Task<bool> ProcessEvent(string eventName, string message)
        {
            try
            {
                eventName = ProcessEventName(eventName);

                if (SubscriptionManager.HasSubscriptionsForEvent(eventName)) return false;

                var subscriptions = SubscriptionManager.GetHandlersForEvent(eventName);

                using (var scope = ServiceProvider.CreateScope())
                {
                    foreach (var item in subscriptions)
                    {
                        var handler = ServiceProvider.GetService(item.HandlerType);

                        if (handler == null) continue;

                        Type eventType = SubscriptionManager.GetEventTypeByName(eventBusConfig.FullEventName);

                        object? integrationEvent = JsonConvert.DeserializeObject(message, eventType);

                        if (integrationEvent is not IntegrationEvent) continue;

                        var concreteType = typeof(IIntegrationEventHandler<>).MakeGenericType(eventType);

                        await (Task)concreteType.GetMethod("Handle").Invoke(handler, [integrationEvent]);
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
