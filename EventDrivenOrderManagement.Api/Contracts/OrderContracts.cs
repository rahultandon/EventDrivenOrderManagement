using EventDrivenOrderManagement.Api.Domain;

namespace EventDrivenOrderManagement.Api.Contracts;

public sealed record CreateOrderRequest(Guid CustomerId, IReadOnlyList<CreateOrderItemRequest> Items);

public sealed record CreateOrderItemRequest(string Sku, int Quantity, decimal UnitPrice);

public sealed record OrderDto(
    Guid Id,
    Guid CustomerId,
    string Status,
    decimal Total,
    DateTimeOffset CreatedAtUtc,
    IReadOnlyList<OrderItemDto> Items)
{
    public static OrderDto From(Order order) =>
        new(
            order.Id,
            order.CustomerId,
            order.Status.ToString(),
            order.Total,
            order.CreatedAtUtc,
            order.Items.Select(x => new OrderItemDto(x.Sku, x.Quantity, x.UnitPrice)).ToList());
}

public sealed record OrderItemDto(string Sku, int Quantity, decimal UnitPrice);
