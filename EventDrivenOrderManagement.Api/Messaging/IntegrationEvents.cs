namespace EventDrivenOrderManagement.Api.Messaging;

public interface IIntegrationEvent
{
    Guid OrderId { get; }
}

public sealed record OrderCreated(Guid OrderId, Guid CustomerId, decimal Total) : IIntegrationEvent;

public sealed record InventoryReserved(Guid OrderId) : IIntegrationEvent;

public sealed record PaymentAuthorized(Guid OrderId) : IIntegrationEvent;

public sealed record ShipmentRequested(Guid OrderId) : IIntegrationEvent;

public sealed record OrderCompleted(Guid OrderId) : IIntegrationEvent;
