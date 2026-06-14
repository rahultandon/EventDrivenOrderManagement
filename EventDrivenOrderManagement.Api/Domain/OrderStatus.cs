namespace EventDrivenOrderManagement.Api.Domain;

public enum OrderStatus
{
    Pending = 0,
    InventoryReserved = 1,
    PaymentAuthorized = 2,
    ShipmentRequested = 3,
    Completed = 4,
    Failed = 5
}
