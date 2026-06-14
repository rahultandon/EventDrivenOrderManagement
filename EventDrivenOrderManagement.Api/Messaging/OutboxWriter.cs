using System.Text.Json;

namespace EventDrivenOrderManagement.Api.Messaging;

public static class OutboxWriter
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);

    public static OutboxMessage ToMessage<TEvent>(TEvent integrationEvent)
        where TEvent : IIntegrationEvent =>
        new()
        {
            Type = typeof(TEvent).Name,
            Payload = JsonSerializer.Serialize(integrationEvent, SerializerOptions)
        };
}
