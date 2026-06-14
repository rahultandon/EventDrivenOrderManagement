# Event-Driven Order Management System

C#/.NET 10 sample using SQL Server, EF Core, integration events, and the transactional outbox pattern.

## What it does

- `POST /orders` creates an order and writes an `OrderCreated` event into `OutboxMessages` in the same SQL transaction.
- `OutboxDispatcher` polls unprocessed outbox messages.
- Event handlers simulate the order workflow:
  - `OrderCreated` -> reserve inventory
  - `InventoryReserved` -> authorize payment
  - `PaymentAuthorized` -> request shipment
  - `ShipmentRequested` -> complete order

This is intentionally in-process for easy learning and local execution. In production, the outbox dispatcher would publish to Kafka, RabbitMQ, Azure Service Bus, or another broker, and each downstream service would own its own database.

## Project layout

```text
EventDrivenOrderManagement.Api/
  Domain/           Order aggregate and status model
  Infrastructure/   EF Core DbContext and outbox background service
  Messaging/        Integration event contracts and dispatcher
  Services/         Order API service plus event handlers
sql/
  schema.sql        SQL Server database schema
```

## Prerequisites

- .NET SDK 10
- SQL Server LocalDB or SQL Server

## Create the database

Run the schema script against SQL Server:

```powershell
sqlcmd -S "(localdb)\MSSQLLocalDB" -i .\sql\schema.sql
```

If you use a different SQL Server instance, update `EventDrivenOrderManagement.Api/appsettings.json`.

## Run

```powershell
cd .\EventDrivenOrderManagement.Api
dotnet restore
dotnet run
```

Open Swagger at the URL printed by `dotnet run`, usually:

```text
https://localhost:7xxx/swagger
```

## Example request

```http
POST /orders
Content-Type: application/json

{
  "customerId": "11111111-1111-1111-1111-111111111111",
  "items": [
    { "sku": "SKU-100", "quantity": 2, "unitPrice": 49.99 },
    { "sku": "SKU-200", "quantity": 1, "unitPrice": 19.50 }
  ]
}
```

After a few polling cycles, `GET /orders/{id}` should show the status as `Completed`.
