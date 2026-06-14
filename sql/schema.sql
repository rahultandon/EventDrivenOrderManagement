CREATE DATABASE EventDrivenOrders;
GO

USE EventDrivenOrders;
GO

CREATE TABLE dbo.Orders
(
    Id uniqueidentifier NOT NULL CONSTRAINT PK_Orders PRIMARY KEY,
    CustomerId uniqueidentifier NOT NULL,
    Status nvarchar(40) NOT NULL,
    CreatedAtUtc datetimeoffset(7) NOT NULL
);
GO

CREATE TABLE dbo.OrderItems
(
    Id uniqueidentifier NOT NULL CONSTRAINT PK_OrderItems PRIMARY KEY,
    OrderId uniqueidentifier NOT NULL,
    Sku nvarchar(64) NOT NULL,
    Quantity int NOT NULL,
    UnitPrice decimal(18, 2) NOT NULL,
    CONSTRAINT FK_OrderItems_Orders_OrderId
        FOREIGN KEY (OrderId) REFERENCES dbo.Orders(Id) ON DELETE CASCADE,
    CONSTRAINT CK_OrderItems_Quantity_Positive CHECK (Quantity > 0),
    CONSTRAINT CK_OrderItems_UnitPrice_NonNegative CHECK (UnitPrice >= 0)
);
GO

CREATE INDEX IX_OrderItems_OrderId ON dbo.OrderItems(OrderId);
GO

CREATE TABLE dbo.OutboxMessages
(
    Id uniqueidentifier NOT NULL CONSTRAINT PK_OutboxMessages PRIMARY KEY,
    Type nvarchar(200) NOT NULL,
    Payload nvarchar(max) NOT NULL,
    OccurredAtUtc datetimeoffset(7) NOT NULL,
    ProcessedAtUtc datetimeoffset(7) NULL,
    Error nvarchar(max) NULL
);
GO

CREATE INDEX IX_OutboxMessages_ProcessedAtUtc_OccurredAtUtc
    ON dbo.OutboxMessages(ProcessedAtUtc, OccurredAtUtc);
GO
