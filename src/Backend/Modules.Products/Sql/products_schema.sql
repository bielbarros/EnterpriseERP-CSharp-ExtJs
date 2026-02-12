-- Products module schema

CREATE TABLE [dbo].[Categories] (
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
    [TenantId] UNIQUEIDENTIFIER NOT NULL,
    [Name] NVARCHAR(200) NOT NULL
);

CREATE TABLE [dbo].[Brands] (
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
    [TenantId] UNIQUEIDENTIFIER NOT NULL,
    [Name] NVARCHAR(200) NOT NULL
);

CREATE TABLE [dbo].[Products] (
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
    [TenantId] UNIQUEIDENTIFIER NOT NULL,
    [SKU] NVARCHAR(100) NOT NULL,
    [Barcode] NVARCHAR(100) NULL,
    [Name] NVARCHAR(300) NOT NULL,
    [Description] NVARCHAR(MAX) NULL,
    [CategoryId] UNIQUEIDENTIFIER NULL,
    [BrandId] UNIQUEIDENTIFIER NULL,
    [UnitOfMeasure] NVARCHAR(20) NULL,
    [Cost] DECIMAL(18,2) NOT NULL,
    [Price] DECIMAL(18,2) NOT NULL,
    [MarginPercent] DECIMAL(5,2) NOT NULL,
    [MinStock] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [ControlsStock] BIT NOT NULL DEFAULT 1,
    [IsActive] BIT NOT NULL DEFAULT 1,
    [CreatedAt] DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    [UpdatedAt] DATETIME2 NULL,
    CONSTRAINT FK_Products_Category FOREIGN KEY (CategoryId) REFERENCES [dbo].[Categories](Id),
    CONSTRAINT FK_Products_Brand FOREIGN KEY (BrandId) REFERENCES [dbo].[Brands](Id)
);

CREATE UNIQUE INDEX UX_Products_Tenant_SKU ON [dbo].[Products]([TenantId], [SKU]);
CREATE INDEX IX_Products_CategoryId ON [dbo].[Products]([CategoryId]);
CREATE INDEX IX_Products_BrandId ON [dbo].[Products]([BrandId]);

CREATE TABLE [dbo].[ProductPriceHistory] (
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
    [ProductId] UNIQUEIDENTIFIER NOT NULL,
    [OldPrice] DECIMAL(18,2) NOT NULL,
    [NewPrice] DECIMAL(18,2) NOT NULL,
    [OldCost] DECIMAL(18,2) NOT NULL,
    [NewCost] DECIMAL(18,2) NOT NULL,
    [ChangedByUserId] UNIQUEIDENTIFIER NULL,
    [ChangedAt] DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    [Reason] NVARCHAR(1000) NULL,
    CONSTRAINT FK_ProductPriceHistory_Product FOREIGN KEY (ProductId) REFERENCES [dbo].[Products](Id)
);

CREATE INDEX IX_ProductPriceHistory_ProductId ON [dbo].[ProductPriceHistory]([ProductId]);

