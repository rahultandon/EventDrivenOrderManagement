using EventDrivenOrderManagement.Api.Infrastructure;
using EventDrivenOrderManagement.Api.Messaging;
using Microsoft.EntityFrameworkCore;

namespace EventDrivenOrderManagement.Api.Services;

public sealed class OrderCompletedHandler(OrderDbContext db, ILogger<OrderCompletedHandler> logger)
    : IEventHandler<ShipmentRequested>
{
    public async Task HandleAsync(ShipmentRequested integrationEvent, CancellationToken cancellationToken)
    {
        var order = await db.Orders.SingleAsync(x => x.Id == integrationEvent.OrderId, cancellationToken);

        logger.LogInformation("Completing order {OrderId}", integrationEvent.OrderId);
        order.MarkCompleted();
        db.OutboxMessages.Add(OutboxWriter.ToMessage(new OrderCompleted(order.Id)));
        await db.SaveChangesAsync(cancellationToken);
    }
}
