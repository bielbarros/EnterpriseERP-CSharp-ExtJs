-- Companies module schema

CREATE TABLE [dbo].[Companies] (
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
    [TenantId] UNIQUEIDENTIFIER NOT NULL,
    [Name] NVARCHAR(200) NOT NULL,
    [Cnpj] NVARCHAR(20) NOT NULL UNIQUE,
    [LogoUrl] NVARCHAR(500) NULL,
    [IsActive] BIT NOT NULL DEFAULT 1,
    [Street] NVARCHAR(200) NULL,
    [Number] NVARCHAR(20) NULL,
    [Complement] NVARCHAR(200) NULL,
    [Neighborhood] NVARCHAR(100) NULL,
    [City] NVARCHAR(100) NULL,
    [State] NVARCHAR(50) NULL,
    [PostalCode] NVARCHAR(20) NULL,
    [CreatedAt] DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);

CREATE INDEX IX_Companies_TenantId ON [dbo].[Companies]([TenantId]);

