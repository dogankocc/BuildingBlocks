using EventBus.Base.Abstraction;
using EventBus.Base.Events;
using EventBus.Base.Models;

namespace EventBus.Base.SubManagers
{
    public class InMemoryEventBusManager : ISubscriptionManager
    {
        private readonly Dictionary<string, List<SubscriptionInfo>> _handlers;
        private readonly List<Type> _eventTypes;

        public event EventHandler<string> OnEventRemoved;
        public Func<string, string> eventNameGetter;
        public bool IsEmpty => !_handlers.Keys.Any();

        public InMemoryEventBusManager(Func<string, string> eventNameGetter)
        {
            _handlers = new Dictionary<string, List<SubscriptionInfo>>();
            _eventTypes = new List<Type>();
            this.eventNameGetter = eventNameGetter;
        }

        public void AddSubscription<GI, GIEH>()
        where GI : IntegrationEvent
        where GIEH : IIntegrationEventHandler<GI>
        {
            string eventName = GetEventKey<GI>();

            AddSubscription(typeof(GIEH), eventName);

            if (!_eventTypes.Contains(typeof(GI)))
                _eventTypes.Add(typeof(GI));
        }

        private void AddSubscription(Type handlerType, string eventName)
        {
            if (!HasSubscriptionsForEvent(eventName))
                _handlers.Add(eventName, new List<SubscriptionInfo>());

            if (_handlers[eventName].Any(e => e.HandlerType == handlerType))
                throw new ArgumentException($"HandlerType {handlerType.Name} already registered  for '{eventName}'", nameof(handlerType));

            _handlers[eventName].Add(SubscriptionInfo.Typed(handlerType));
        }

        public void RemoveSubscription<GI, GIEH>()
            where GI : IntegrationEvent
            where GIEH : IIntegrationEventHandler<GI>
        {
            SubscriptionInfo? handlerToRemove = FindSubscriptionToRemove<GI, GIEH>();
            string eventName = GetEventKey<GI>();
            RemoveHandler(eventName, handlerToRemove);
        }

        private void RemoveHandler(string eventName, SubscriptionInfo? subsToRemove)
        {
            if (subsToRemove == null) return;

            _handlers[eventName].Remove(subsToRemove);

            if (_handlers[eventName].Any()) return;

            _handlers.Remove(eventName);

            var eventType = _eventTypes.SingleOrDefault(e => e.Name == eventName);

            if (eventType != null)
                _eventTypes.Remove(eventType);

            RaiseOnEventRemoved(eventName);
        }
        private void RaiseOnEventRemoved(string eventName)
        {
            var handler = OnEventRemoved;

            handler?.Invoke(this, eventName);
        }
        public bool HasSubscriptionsForEvent<GI>(string eventName) where GI : IntegrationEvent
        {
            string key = GetEventKey<GI>();

            return HasSubscriptionsForEvent(key);
        }

        public bool HasSubscriptionsForEvent(string eventName) => _handlers.ContainsKey(eventName);

        public void Clear() => _handlers.Clear();

        public IEnumerable<SubscriptionInfo> GetHandlersForEvent<GI>() where GI : IntegrationEvent
        {
            var key = GetEventKey<GI>();

            return GetHandlersForEvent(key);
        }

        public IEnumerable<SubscriptionInfo> GetHandlersForEvent(string eventName) => _handlers[eventName];

        public string GetEventKey<GI>()
        {
            string eventName = typeof(GI).Name;
            return eventNameGetter(eventName);
        }
        public Type GetEventTypeByName(string eventName) => _eventTypes.SingleOrDefault(e => e.Name == eventName) ?? throw new ArgumentNullException($"{eventName} is Null");
        private SubscriptionInfo? FindSubscriptionToRemove<GI, GIEH>() where GI : IntegrationEvent where GIEH : IIntegrationEventHandler<GI>
        {
            string eventName = GetEventKey<GI>();
            return FindSubscriptionToRemove(eventName, typeof(GI));
        }
        private SubscriptionInfo? FindSubscriptionToRemove(string eventName, Type handlerType)
        {
            if (!HasSubscriptionsForEvent(eventName)) return null;

            return _handlers[eventName].SingleOrDefault(e => e.HandlerType == handlerType);
        }

    }
}
