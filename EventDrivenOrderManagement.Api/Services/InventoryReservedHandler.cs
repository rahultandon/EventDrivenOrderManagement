using EventDrivenOrderManagement.Api.Domain;
using EventDrivenOrderManagement.Api.Infrastructure;
using EventDrivenOrderManagement.Api.Messaging;
using Microsoft.EntityFrameworkCore;

namespace EventDrivenOrderManagement.Api.Services;

public sealed class InventoryReservedHandler(OrderDbContext db, ILogger<InventoryReservedHandler> logger)
    : IEventHandler<OrderCreated>
{
    public async Task HandleAsync(OrderCreated integrationEvent, CancellationToken cancellationToken)
    {
        var order = await db.Orders.SingleAsync(x => x.Id == integrationEvent.OrderId, cancellationToken);

        if (order.Status != OrderStatus.Pending)
        {
            return;
        }

        logger.LogInformation("Reserving inventory for order {OrderId}", integrationEvent.OrderId);
        order.MarkInventoryReserved();
        db.OutboxMessages.Add(OutboxWriter.ToMessage(new InventoryReserved(order.Id)));
        await db.SaveChangesAsync(cancellationToken);
    }
}
