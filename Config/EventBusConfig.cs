
namespace EventBus.Base.Config
{
    public class EventBusConfig
    {
        public static int ConnectionRetyCount { get; set; } = 5;
        public static string DefaultTopicName { get; set; } = "EcomEventBus";
        public string ConnectionString { get; set; } = string.Empty;
        public string SubscriberClientAppName { get; set; } = string.Empty;
        public string EventNamePrefix { get; set; } = string.Empty;
        public string EventNameSuffix { get; set; } = "IntegrationEvent";
        public EventBusType EventBusType { get; set; } = EventBusType.RabbitMQ;
        public object Connection { get; set; }
        public bool DeleteEventPrefix => string.IsNullOrWhiteSpace(EventNamePrefix);
        public bool DeleteEventSuffix => string.IsNullOrWhiteSpace(EventNameSuffix);
        public string FullEventName => $"{EventNamePrefix}{EventNameSuffix}";

    }

    public enum EventBusType
    {
        RabbitMQ = 0,
        AzureServiceBus = 1
    }
}
