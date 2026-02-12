-- Schema for Modules.Auth
-- Tabelas: Users, Roles, UserRoles, RefreshTokens
-- Atenção: ferramentas de migração (EF Core) são recomendadas; este script é referência inicial.

CREATE TABLE [dbo].[Users] (
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
    [TenantId] UNIQUEIDENTIFIER NOT NULL,
    [Email] NVARCHAR(256) NOT NULL UNIQUE,
    [PasswordHash] NVARCHAR(512) NOT NULL,
    [Name] NVARCHAR(200) NULL,
    [IsActive] BIT NOT NULL DEFAULT 1,
    [CreatedAt] DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);

CREATE TABLE [dbo].[Roles] (
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
    [Name] NVARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE [dbo].[UserRoles] (
    [UserId] UNIQUEIDENTIFIER NOT NULL,
    [RoleId] UNIQUEIDENTIFIER NOT NULL,
    CONSTRAINT PK_UserRoles PRIMARY KEY (UserId, RoleId),
    CONSTRAINT FK_UserRoles_User FOREIGN KEY (UserId) REFERENCES [dbo].[Users](Id),
    CONSTRAINT FK_UserRoles_Role FOREIGN KEY (RoleId) REFERENCES [dbo].[Roles](Id)
);

CREATE TABLE [dbo].[RefreshTokens] (
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
    [Token] NVARCHAR(512) NOT NULL UNIQUE,
    [UserId] UNIQUEIDENTIFIER NOT NULL,
    [ExpiresAt] DATETIME2 NOT NULL,
    [CreatedAt] DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    [RevokedAt] DATETIME2 NULL,
    CONSTRAINT FK_RefreshTokens_User FOREIGN KEY (UserId) REFERENCES [dbo].[Users](Id)
);

-- Índices recomendados
CREATE INDEX IX_RefreshTokens_UserId ON [dbo].[RefreshTokens]([UserId]);
CREATE INDEX IX_Users_TenantId ON [dbo].[Users]([TenantId]);

-- Seed roles
INSERT INTO [dbo].[Roles] (Id, Name) VALUES (NEWID(), 'Admin');
INSERT INTO [dbo].[Roles] (Id, Name) VALUES (NEWID(), 'Usuário');
INSERT INTO [dbo].[Roles] (Id, Name) VALUES (NEWID(), 'Financeiro');

CREATE TABLE [dbo].[PasswordResetTokens] (
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
    [TokenHash] NVARCHAR(128) NOT NULL UNIQUE,
    [UserId] UNIQUEIDENTIFIER NOT NULL,
    [ExpiresAt] DATETIME2 NOT NULL,
    [CreatedAt] DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    [UsedAt] DATETIME2 NULL,
    CONSTRAINT FK_PasswordResetTokens_User FOREIGN KEY (UserId) REFERENCES [dbo].[Users](Id)
);

CREATE INDEX IX_PasswordResetTokens_UserId ON [dbo].[PasswordResetTokens]([UserId]);

