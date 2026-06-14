using EventDrivenOrderManagement.Api.Contracts;
using EventDrivenOrderManagement.Api.Domain;
using EventDrivenOrderManagement.Api.Infrastructure;
using EventDrivenOrderManagement.Api.Messaging;
using EventDrivenOrderManagement.Api.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<OrderDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("OrderDb"));
});

builder.Services.Configure<OutboxOptions>(builder.Configuration.GetSection("Outbox"));
builder.Services.AddScoped<OrderService>();
builder.Services.AddScoped<IEventHandler<OrderCreated>, InventoryReservedHandler>();
builder.Services.AddScoped<IEventHandler<InventoryReserved>, PaymentAuthorizedHandler>();
builder.Services.AddScoped<IEventHandler<PaymentAuthorized>, ShipmentRequestedHandler>();
builder.Services.AddScoped<IEventHandler<ShipmentRequested>, OrderCompletedHandler>();
builder.Services.AddScoped<DomainEventDispatcher>();
builder.Services.AddHostedService<OutboxDispatcher>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.MapPost("/orders", async (CreateOrderRequest request, OrderService service, CancellationToken ct) =>
{
    var order = await service.CreateOrderAsync(request.CustomerId, request.Items, ct);
    return Results.Created($"/orders/{order.Id}", OrderDto.From(order));
});

app.MapGet("/orders/{id:guid}", async (Guid id, OrderDbContext db, CancellationToken ct) =>
{
    var order = await db.Orders
        .AsNoTracking()
        .Include(x => x.Items)
        .SingleOrDefaultAsync(x => x.Id == id, ct);

    return order is null ? Results.NotFound() : Results.Ok(OrderDto.From(order));
});

app.MapGet("/orders", async (OrderDbContext db, CancellationToken ct) =>
{
    var orders = await db.Orders
        .AsNoTracking()
        .Include(x => x.Items)
        .OrderByDescending(x => x.CreatedAtUtc)
        .Take(50)
        .Select(x => OrderDto.From(x))
        .ToListAsync(ct);

    return Results.Ok(orders);
});

app.Run();
