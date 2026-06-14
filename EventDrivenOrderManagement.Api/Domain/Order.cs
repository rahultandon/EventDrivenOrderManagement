namespace EventDrivenOrderManagement.Api.Domain;

public sealed class Order
{
    private readonly List<OrderItem> _items = [];

    private Order()
    {
    }

    private Order(Guid customerId, IEnumerable<OrderItem> items)
    {
        Id = Guid.NewGuid();
        CustomerId = customerId;
        Status = OrderStatus.Pending;
        CreatedAtUtc = DateTimeOffset.UtcNow;
        _items.AddRange(items);
    }

    public Guid Id { get; private set; }
    public Guid CustomerId { get; private set; }
    public OrderStatus Status { get; private set; }
    public DateTimeOffset CreatedAtUtc { get; private set; }
    public IReadOnlyCollection<OrderItem> Items => _items;
    public decimal Total => _items.Sum(x => x.Quantity * x.UnitPrice);

    public static Order Create(Guid customerId, IReadOnlyList<OrderItem> items)
    {
        if (customerId == Guid.Empty)
        {
            throw new ArgumentException("Customer id is required.", nameof(customerId));
        }

        if (items.Count == 0)
        {
            throw new ArgumentException("At least one order item is required.", nameof(items));
        }

        return new Order(customerId, items);
    }

    public void MarkInventoryReserved() => Status = OrderStatus.InventoryReserved;

    public void MarkPaymentAuthorized() => Status = OrderStatus.PaymentAuthorized;

    public void MarkShipmentRequested() => Status = OrderStatus.ShipmentRequested;

    public void MarkCompleted() => Status = OrderStatus.Completed;
}
