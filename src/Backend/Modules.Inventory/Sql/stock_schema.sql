-- Inventory module schema

CREATE TABLE [dbo].[StockMovements] (
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
    [ProductId] UNIQUEIDENTIFIER NOT NULL,
    [CompanyId] UNIQUEIDENTIFIER NOT NULL,
    [Type] INT NOT NULL,
    [Quantity] DECIMAL(18,2) NOT NULL,
    [OccurredAt] DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    [Reference] NVARCHAR(200) NULL,
    [UserId] UNIQUEIDENTIFIER NULL,
    [Note] NVARCHAR(1000) NULL
);

CREATE INDEX IX_StockMovements_Product_Company ON [dbo].[StockMovements]([ProductId], [CompanyId]);

