-- Clients module schema

CREATE TABLE [dbo].[Clients] (
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
    [TenantId] UNIQUEIDENTIFIER NOT NULL,
    [Type] INT NOT NULL,
    [Name] NVARCHAR(200) NOT NULL,
    [CpfCnpj] NVARCHAR(20) NOT NULL UNIQUE,
    [InscricaoEstadual] NVARCHAR(50) NULL,
    [CreditLimit] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [IsActive] BIT NOT NULL DEFAULT 1,
    [IsDeleted] BIT NOT NULL DEFAULT 0,
    [CreatedAt] DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);

CREATE TABLE [dbo].[PurchaseHistories] (
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
    [ClientId] UNIQUEIDENTIFIER NOT NULL,
    [Amount] DECIMAL(18,2) NOT NULL,
    [OccurredAt] DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    [Description] NVARCHAR(1000) NULL,
    CONSTRAINT FK_PurchaseHistories_Client FOREIGN KEY (ClientId) REFERENCES [dbo].[Clients](Id)
);

CREATE INDEX IX_Clients_TenantId ON [dbo].[Clients]([TenantId]);
CREATE INDEX IX_PurchaseHistories_ClientId ON [dbo].[PurchaseHistories]([ClientId]);

