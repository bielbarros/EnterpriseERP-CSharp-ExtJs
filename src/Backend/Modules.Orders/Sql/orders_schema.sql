-- Orders module schema

CREATE TABLE [dbo].[Orders] (
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
    [TenantId] UNIQUEIDENTIFIER NOT NULL,
    [CompanyId] UNIQUEIDENTIFIER NOT NULL,
    [ClientId] UNIQUEIDENTIFIER NOT NULL,
    [CreatedAt] DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    [Status] INT NOT NULL DEFAULT 0,
    [TotalAmount] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [TotalTaxes] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [TotalDiscounts] DECIMAL(18,2) NOT NULL DEFAULT 0
);

CREATE TABLE [dbo].[OrderItems] (
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
    [OrderId] UNIQUEIDENTIFIER NOT NULL,
    [ProductId] UNIQUEIDENTIFIER NOT NULL,
    [Quantity] DECIMAL(18,2) NOT NULL,
    [UnitPrice] DECIMAL(18,2) NOT NULL,
    [Discount] DECIMAL(18,2) NOT NULL,
    [Taxes] DECIMAL(18,2) NOT NULL,
    [LineTotal] DECIMAL(18,2) NOT NULL,
    CONSTRAINT FK_OrderItems_Order FOREIGN KEY (OrderId) REFERENCES [dbo].[Orders](Id)
);

CREATE TABLE [dbo].[OrderPayments] (
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
    [OrderId] UNIQUEIDENTIFIER NOT NULL,
    [Amount] DECIMAL(18,2) NOT NULL,
    [PaidAt] DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    [Method] NVARCHAR(100) NULL,
    CONSTRAINT FK_OrderPayments_Order FOREIGN KEY (OrderId) REFERENCES [dbo].[Orders](Id)
);

CREATE INDEX IX_Orders_CompanyId ON [dbo].[Orders]([CompanyId]);
CREATE INDEX IX_OrderItems_OrderId ON [dbo].[OrderItems]([OrderId]);
CREATE INDEX IX_OrderPayments_OrderId ON [dbo].[OrderPayments]([OrderId]);

