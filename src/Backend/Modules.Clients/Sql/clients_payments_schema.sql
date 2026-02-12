-- Payments table for Clients module

CREATE TABLE [dbo].[Payments] (
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
    [ClientId] UNIQUEIDENTIFIER NOT NULL,
    [Amount] DECIMAL(18,2) NOT NULL,
    [PaidAt] DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    [Description] NVARCHAR(500) NULL,
    CONSTRAINT FK_Payments_Client FOREIGN KEY (ClientId) REFERENCES [dbo].[Clients](Id)
);

CREATE INDEX IX_Payments_ClientId ON [dbo].[Payments]([ClientId]);

