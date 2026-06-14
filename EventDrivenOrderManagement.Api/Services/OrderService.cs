using EventDrivenOrderManagement.Api.Contracts;
using EventDrivenOrderManagement.Api.Domain;
using EventDrivenOrderManagement.Api.Infrastructure;
using EventDrivenOrderManagement.Api.Messaging;

namespace EventDrivenOrderManagement.Api.Services;

public sealed class OrderService(OrderDbContext db)
{
    public async Task<Order> CreateOrderAsync(
        Guid customerId,
        IReadOnlyList<CreateOrderItemRequest> requestItems,
        CancellationToken cancellationToken)
    {
        var items = requestItems
            .Select(x => new OrderItem(x.Sku, x.Quantity, x.UnitPrice))
            .ToList();

        var order = Order.Create(customerId, items);

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        db.Orders.Add(order);
        db.OutboxMessages.Add(OutboxWriter.ToMessage(new OrderCreated(order.Id, order.CustomerId, order.Total)));

        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return order;
    }
}
