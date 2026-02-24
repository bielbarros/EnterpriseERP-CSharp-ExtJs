Acessos:

Email: teste@teste.com
Senha: 123456


SET NOCOUNT ON;
BEGIN TRAN;

-- CONFIG
DECLARE @TenantId UNIQUEIDENTIFIER = '6e94156d-9313-4a25-bdd0-daec4527917a';
DECLARE @Email NVARCHAR(256) = 'teste@teste.com';
DECLARE @PasswordHash NVARCHAR(512) = '$2a$12$C6UzMDM.H6dfI/f/IKcEeOu1Y1Q9h8Z0nqf7rW8xY2z3A4b5C6DFe'; -- bcrypt para "123456"
DECLARE @UserId UNIQUEIDENTIFIER = NEWID();

-- 1) Roles
IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE Name = 'Usuário') INSERT INTO dbo.Roles (Id, Name) VALUES (NEWID(), 'Usuário');
IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE Name = 'Admin') INSERT INTO dbo.Roles (Id, Name) VALUES (NEWID(), 'Admin');
IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE Name = 'Financeiro') INSERT INTO dbo.Roles (Id, Name) VALUES (NEWID(), 'Financeiro');

-- 2) Usuário (cria ou atualiza tenant)
IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Email = @Email)
BEGIN
    INSERT INTO dbo.Users (Id, TenantId, Email, PasswordHash, Name, IsActive, CreatedAt)
    VALUES (@UserId, @TenantId, @Email, @PasswordHash, 'Usuário Demo', 1, SYSUTCDATETIME());
END
ELSE
BEGIN
    SELECT @UserId = Id FROM dbo.Users WHERE Email = @Email;
    UPDATE dbo.Users SET TenantId = @TenantId WHERE Id = @UserId;
END

-- 3) Vincular role "Usuário"
DECLARE @RoleUsuarioId UNIQUEIDENTIFIER = (SELECT Id FROM dbo.Roles WHERE Name = 'Usuário');
IF NOT EXISTS (SELECT 1 FROM dbo.UserRoles WHERE UserId = @UserId AND RoleId = @RoleUsuarioId)
    INSERT INTO dbo.UserRoles (UserId, RoleId) VALUES (@UserId, @RoleUsuarioId);

-- 4) Empresas (LogoUrl = '')
IF NOT EXISTS (SELECT 1 FROM dbo.Companies WHERE TenantId = @TenantId)
BEGIN
  INSERT INTO dbo.Companies (Id, TenantId, Name, Cnpj, LogoUrl, IsActive, Street, Number, Complement, Neighborhood, City, State, PostalCode, CreatedAt)
  VALUES (NEWID(), @TenantId, 'Kripton Demo - Tenant', '00.000.000/0001-00', '', 1, 'Av. Demo', '100', '', 'Centro', 'São Paulo', 'SP', '01000-000', SYSUTCDATETIME()),
         (NEWID(), @TenantId, 'Kripton Filial - Tenant', '11.111.111/0001-11', '', 1, 'Rua Demo', '200', '', 'Bairro', 'Campinas', 'SP', '13000-000', SYSUTCDATETIME());
END

-- 5) Clientes (upsert por CpfCnpj)
DECLARE @ClientCpf1 NVARCHAR(20) = '12345678901';
DECLARE @ClientCpf2 NVARCHAR(20) = '12345678000199';
DECLARE @Client1 UNIQUEIDENTIFIER = NULL;
DECLARE @Client2 UNIQUEIDENTIFIER = NULL;

SELECT @Client1 = Id FROM dbo.Clients WHERE CpfCnpj = @ClientCpf1;
IF @Client1 IS NULL
BEGIN
  SET @Client1 = NEWID();
  INSERT INTO dbo.Clients (Id, TenantId, Type, Name, CpfCnpj, InscricaoEstadual, CreditLimit, IsActive, IsDeleted, CreatedAt)
  VALUES (@Client1, @TenantId, 0, 'Cliente Demo Físico', @ClientCpf1, NULL, 2000.00, 1, 0, SYSUTCDATETIME());
END
ELSE
  UPDATE dbo.Clients SET TenantId = @TenantId WHERE Id = @Client1;

SELECT @Client2 = Id FROM dbo.Clients WHERE CpfCnpj = @ClientCpf2;
IF @Client2 IS NULL
BEGIN
  SET @Client2 = NEWID();
  INSERT INTO dbo.Clients (Id, TenantId, Type, Name, CpfCnpj, InscricaoEstadual, CreditLimit, IsActive, IsDeleted, CreatedAt)
  VALUES (@Client2, @TenantId, 1, 'Cliente Demo Jurídico', @ClientCpf2, '123456789', 50000.00, 1, 0, SYSUTCDATETIME());
END
ELSE
  UPDATE dbo.Clients SET TenantId = @TenantId WHERE Id = @Client2;

-- 6) Produtos (insere se não houver)
IF NOT EXISTS (SELECT 1 FROM dbo.Products WHERE TenantId = @TenantId)
BEGIN
  INSERT INTO dbo.Products (Id, TenantId, SKU, Barcode, Name, Description, UnitOfMeasure, Cost, Price, MarginPercent, MinStock, ControlsStock, IsActive, CreatedAt)
  VALUES (NEWID(), @TenantId, 'SKU-TEN-001', '7890000000100', 'Produto Tenant A', 'Descrição A', 'UN', 1.00, 5.00, 400.00, 5, 1, 1, SYSUTCDATETIME()),
         (NEWID(), @TenantId, 'SKU-TEN-002', '7890000000200', 'Produto Tenant B', 'Descrição B', 'UN', 2.50, 12.00, 380.00, 10, 1, 1, SYSUTCDATETIME()),
         (NEWID(), @TenantId, 'SKU-TEN-003', '7890000000300', 'Produto Tenant C', 'Descrição C', 'UN', 0.30, 1.50, 400.00, 20, 1, 1, SYSUTCDATETIME());
END

-- 7) Identificadores úteis (sem TOP + OFFSET compatível)
DECLARE @FirstCompanyId UNIQUEIDENTIFIER =
    (SELECT Id FROM dbo.Companies WHERE TenantId = @TenantId ORDER BY CreatedAt OFFSET 0 ROWS FETCH NEXT 1 ROWS ONLY);

DECLARE @P1 UNIQUEIDENTIFIER = (
  SELECT Id FROM dbo.Products WHERE TenantId = @TenantId ORDER BY CreatedAt OFFSET 0 ROWS FETCH NEXT 1 ROWS ONLY
);
DECLARE @P2 UNIQUEIDENTIFIER = (
  SELECT Id FROM dbo.Products WHERE TenantId = @TenantId ORDER BY CreatedAt OFFSET 1 ROWS FETCH NEXT 1 ROWS ONLY
);
DECLARE @P3 UNIQUEIDENTIFIER = (
  SELECT Id FROM dbo.Products WHERE TenantId = @TenantId ORDER BY CreatedAt OFFSET 2 ROWS FETCH NEXT 1 ROWS ONLY
);

-- 8) Movimentações iniciais (se não houver)
IF @FirstCompanyId IS NOT NULL AND @P1 IS NOT NULL
BEGIN
  IF NOT EXISTS (SELECT 1 FROM dbo.StockMovements WHERE ProductId = @P1 AND CompanyId = @FirstCompanyId)
  BEGIN
    INSERT INTO dbo.StockMovements (Id, ProductId, CompanyId, Type, Quantity, OccurredAt, Reference, UserId, Note)
    VALUES (NEWID(), @P1, @FirstCompanyId, 1, 100.00, SYSUTCDATETIME(), 'InitialStock', @UserId, 'Entrada inicial'),
           (NEWID(), @P2, @FirstCompanyId, 1, 50.00, SYSUTCDATETIME(), 'InitialStock', @UserId, 'Entrada inicial'),
           (NEWID(), @P3, @FirstCompanyId, 1, 200.00, SYSUTCDATETIME(), 'InitialStock', @UserId, 'Entrada inicial');
  END
END

-- 9) Pedidos de exemplo (cria apenas se não houver)
IF NOT EXISTS (SELECT 1 FROM dbo.Orders WHERE TenantId = @TenantId)
BEGIN
  DECLARE @OrderA UNIQUEIDENTIFIER = NEWID();
  INSERT INTO dbo.Orders (Id, TenantId, CompanyId, ClientId, CreatedAt, Status, TotalAmount, TotalTaxes, TotalDiscounts)
  VALUES (@OrderA, @TenantId, @FirstCompanyId, @Client1, SYSUTCDATETIME(), 0, 0.00, 0.00, 0.00);

  INSERT INTO dbo.OrderItems (Id, OrderId, ProductId, Quantity, UnitPrice, Discount, Taxes, LineTotal)
  VALUES (NEWID(), @OrderA, @P1, 5.00, 5.00, 0.00, 0.00, 25.00),
         (NEWID(), @OrderA, @P2, 1.00, 12.00, 0.00, 0.00, 12.00);

  UPDATE dbo.Orders
  SET TotalAmount = (SELECT ISNULL(SUM(LineTotal),0) FROM dbo.OrderItems WHERE OrderId = @OrderA)
  WHERE Id = @OrderA;
END

-- 10) Contas a receber (para pedidos confirmados sem AR)
INSERT INTO dbo.AccountsReceivable (Id, OrderId, CompanyId, ClientId, DueDate, Amount, RemainingAmount, Status, Description, CreatedAt)
SELECT NEWID(), o.Id, o.CompanyId, o.ClientId, DATEADD(day,30,SYSUTCDATETIME()), o.TotalAmount, o.TotalAmount, 0, 'Conta gerada (seed)', SYSUTCDATETIME()
FROM dbo.Orders o
WHERE o.TenantId = @TenantId
  AND o.Status = 1 -- Confirmed
  AND NOT EXISTS (SELECT 1 FROM dbo.AccountsReceivable ar WHERE ar.OrderId = o.Id);

-- 11) Verificações finais
SELECT Id, Email, Name, TenantId FROM dbo.Users WHERE TenantId = @TenantId;
SELECT Id, Name, Cnpj, TenantId FROM dbo.Companies WHERE TenantId = @TenantId;
SELECT Id, Name, CpfCnpj, TenantId FROM dbo.Clients WHERE TenantId = @TenantId;
SELECT Id, SKU, Name, Price, TenantId FROM dbo.Products WHERE TenantId = @TenantId;
SELECT Id, CompanyId, ClientId, Status, TotalAmount, TenantId FROM dbo.Orders WHERE TenantId = @TenantId;

COMMIT TRAN;