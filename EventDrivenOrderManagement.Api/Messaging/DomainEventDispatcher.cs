using System.Text.Json;

namespace EventDrivenOrderManagement.Api.Messaging;

public sealed class DomainEventDispatcher(IServiceProvider serviceProvider)
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);

    private static readonly IReadOnlyDictionary<string, Type> EventTypes = new Dictionary<string, Type>
    {
        [nameof(OrderCreated)] = typeof(OrderCreated),
        [nameof(InventoryReserved)] = typeof(InventoryReserved),
        [nameof(PaymentAuthorized)] = typeof(PaymentAuthorized),
        [nameof(ShipmentRequested)] = typeof(ShipmentRequested),
        [nameof(OrderCompleted)] = typeof(OrderCompleted)
    };

    public async Task DispatchAsync(OutboxMessage message, CancellationToken cancellationToken)
    {
        if (!EventTypes.TryGetValue(message.Type, out var eventType))
        {
            throw new InvalidOperationException($"No event type is registered for '{message.Type}'.");
        }

        var integrationEvent = (IIntegrationEvent?)JsonSerializer.Deserialize(
            message.Payload,
            eventType,
            SerializerOptions);

        if (integrationEvent is null)
        {
            throw new InvalidOperationException($"Could not deserialize outbox message '{message.Id}'.");
        }

        var handlerType = typeof(IEventHandler<>).MakeGenericType(eventType);
        var handlers = serviceProvider.GetServices(handlerType);

        foreach (var handler in handlers)
        {
            var handleMethod = handlerType.GetMethod(nameof(IEventHandler<IIntegrationEvent>.HandleAsync));
            var task = (Task?)handleMethod?.Invoke(handler, [integrationEvent, cancellationToken]);
            if (task is not null)
            {
                await task.ConfigureAwait(false);
            }
        }
    }
}
