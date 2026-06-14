using EventDrivenOrderManagement.Api.Infrastructure;
using EventDrivenOrderManagement.Api.Messaging;
using Microsoft.EntityFrameworkCore;

namespace EventDrivenOrderManagement.Api.Services;

public sealed class ShipmentRequestedHandler(OrderDbContext db, ILogger<ShipmentRequestedHandler> logger)
    : IEventHandler<PaymentAuthorized>
{
    public async Task HandleAsync(PaymentAuthorized integrationEvent, CancellationToken cancellationToken)
    {
        var order = await db.Orders.SingleAsync(x => x.Id == integrationEvent.OrderId, cancellationToken);

        logger.LogInformation("Requesting shipment for order {OrderId}", integrationEvent.OrderId);
        order.MarkShipmentRequested();
        db.OutboxMessages.Add(OutboxWriter.ToMessage(new ShipmentRequested(order.Id)));
        await db.SaveChangesAsync(cancellationToken);
    }
}
