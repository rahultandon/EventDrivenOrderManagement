using EventDrivenOrderManagement.Api.Infrastructure;
using EventDrivenOrderManagement.Api.Messaging;
using Microsoft.EntityFrameworkCore;

namespace EventDrivenOrderManagement.Api.Services;

public sealed class PaymentAuthorizedHandler(OrderDbContext db, ILogger<PaymentAuthorizedHandler> logger)
    : IEventHandler<InventoryReserved>
{
    public async Task HandleAsync(InventoryReserved integrationEvent, CancellationToken cancellationToken)
    {
        var order = await db.Orders.SingleAsync(x => x.Id == integrationEvent.OrderId, cancellationToken);

        logger.LogInformation("Authorizing payment for order {OrderId}", integrationEvent.OrderId);
        order.MarkPaymentAuthorized();
        db.OutboxMessages.Add(OutboxWriter.ToMessage(new PaymentAuthorized(order.Id)));
        await db.SaveChangesAsync(cancellationToken);
    }
}
