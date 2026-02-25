-- Seed realistic corporate data for tenant
-- Usage: run in the target database (KriptonErp_Dev) after backups.
SET NOCOUNT ON;
BEGIN TRAN;

DECLARE @TenantId UNIQUEIDENTIFIER = '6e94156d-9313-4a25-bdd0-daec4527917a';
DECLARE @AdminEmail NVARCHAR(256) = 'teste@teste.com';
DECLARE @PasswordHash NVARCHAR(512) = '$2a$12$C6UzMDM.H6dfI/f/IKcEeOu1Y1Q9h8Z0nqf7rW8xY2z3A4b5C6DFe'; -- bcrypt for 123456
DECLARE @UserId UNIQUEIDENTIFIER = (SELECT Id FROM dbo.Users WHERE Email = @AdminEmail);
IF @UserId IS NULL SET @UserId = NEWID();

-- Roles
IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE Name = 'Usuário') INSERT INTO dbo.Roles (Id, Name) VALUES (NEWID(), 'Usuário');
IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE Name = 'Admin') INSERT INTO dbo.Roles (Id, Name) VALUES (NEWID(), 'Admin');
IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE Name = 'Financeiro') INSERT INTO dbo.Roles (Id, Name) VALUES (NEWID(), 'Financeiro');

-- User (admin for this tenant)
IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Email = @AdminEmail)
BEGIN
    INSERT INTO dbo.Users (Id, TenantId, Email, PasswordHash, Name, IsActive, CreatedAt)
    VALUES (@UserId, @TenantId, @AdminEmail, @PasswordHash, 'Administrador Demo', 1, SYSUTCDATETIME());
END
ELSE
BEGIN
    UPDATE dbo.Users SET TenantId = @TenantId WHERE Email = @AdminEmail;
    SELECT @UserId = Id FROM dbo.Users WHERE Email = @AdminEmail;
END

-- Link Admin role
DECLARE @RoleAdminId UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM dbo.Roles WHERE Name='Admin');
IF EXISTS (SELECT 1 FROM dbo.Users WHERE Id = @UserId) AND NOT EXISTS (SELECT 1 FROM dbo.UserRoles WHERE UserId=@UserId AND RoleId=@RoleAdminId)
    INSERT INTO dbo.UserRoles (UserId, RoleId) VALUES (@UserId, @RoleAdminId);

-- Companies: create 3 realistic companies if not exists
DECLARE @Comp1 UNIQUEIDENTIFIER = NEWID();
DECLARE @Comp2 UNIQUEIDENTIFIER = NEWID();
DECLARE @Comp3 UNIQUEIDENTIFIER = NEWID();

IF NOT EXISTS (SELECT 1 FROM dbo.Companies WHERE TenantId=@TenantId AND Cnpj='12.345.678/0001-90')
BEGIN
    INSERT INTO dbo.Companies (Id, TenantId, Name, Cnpj, LogoUrl, IsActive, Street, Number, Complement, Neighborhood, City, State, PostalCode, CreatedAt)
    VALUES (@Comp1, @TenantId, 'Kripton Soluções Corporativas', '12.345.678/0001-90', '', 1, 'Av. das Nações', '1000', '10º andar', 'Centro', 'São Paulo', 'SP', '01000-000', SYSUTCDATETIME());
END
ELSE SELECT @Comp1 = Id FROM dbo.Companies WHERE TenantId=@TenantId AND Cnpj='12.345.678/0001-90';

IF NOT EXISTS (SELECT 1 FROM dbo.Companies WHERE TenantId=@TenantId AND Cnpj='98.765.432/0001-11')
BEGIN
    INSERT INTO dbo.Companies (Id, TenantId, Name, Cnpj, LogoUrl, IsActive, Street, Number, Complement, Neighborhood, City, State, PostalCode, CreatedAt)
    VALUES (@Comp2, @TenantId, 'Kripton Serviços Industriais', '98.765.432/0001-11', '', 1, 'Rua Industrial', '500', '', 'Distrito Industrial', 'Campinas', 'SP', '13000-000', SYSUTCDATETIME());
END
ELSE SELECT @Comp2 = Id FROM dbo.Companies WHERE TenantId=@TenantId AND Cnpj='98.765.432/0001-11';

IF NOT EXISTS (SELECT 1 FROM dbo.Companies WHERE TenantId=@TenantId AND Cnpj='55.444.333/0001-22')
BEGIN
    INSERT INTO dbo.Companies (Id, TenantId, Name, Cnpj, LogoUrl, IsActive, Street, Number, Complement, Neighborhood, City, State, PostalCode, CreatedAt)
    VALUES (@Comp3, @TenantId, 'Kripton Comércio e Serviços', '55.444.333/0001-22', '', 1, 'Av. Comercio', '250', '', 'Jardim', 'Ribeirão Preto', 'SP', '14000-000', SYSUTCDATETIME());
END
ELSE SELECT @Comp3 = Id FROM dbo.Companies WHERE TenantId=@TenantId AND Cnpj='55.444.333/0001-22';

-- Clients: create a set of corporate clients
DECLARE @ClientA UNIQUEIDENTIFIER = NEWID();
DECLARE @ClientB UNIQUEIDENTIFIER = NEWID();
DECLARE @ClientC UNIQUEIDENTIFIER = NEWID();

IF NOT EXISTS (SELECT 1 FROM dbo.Clients WHERE TenantId=@TenantId AND CpfCnpj='11122233344')
    INSERT INTO dbo.Clients (Id, TenantId, Type, Name, CpfCnpj, InscricaoEstadual, CreditLimit, IsActive, IsDeleted, CreatedAt)
    VALUES (@ClientA, @TenantId, 1, 'ABC Indústria e Comércio LTDA', '11122233344', '123456780', 200000.00, 1, 0, SYSUTCDATETIME());
ELSE SELECT @ClientA = Id FROM dbo.Clients WHERE TenantId=@TenantId AND CpfCnpj='11122233344';

IF NOT EXISTS (SELECT 1 FROM dbo.Clients WHERE TenantId=@TenantId AND CpfCnpj='22233344455')
    INSERT INTO dbo.Clients (Id, TenantId, Type, Name, CpfCnpj, InscricaoEstadual, CreditLimit, IsActive, IsDeleted, CreatedAt)
    VALUES (@ClientB, @TenantId, 1, 'Tecnologia Solida SA', '22233344455', '987654321', 500000.00, 1, 0, SYSUTCDATETIME());
ELSE SELECT @ClientB = Id FROM dbo.Clients WHERE TenantId=@TenantId AND CpfCnpj='22233344455';

IF NOT EXISTS (SELECT 1 FROM dbo.Clients WHERE TenantId=@TenantId AND CpfCnpj='33344455566')
    INSERT INTO dbo.Clients (Id, TenantId, Type, Name, CpfCnpj, InscricaoEstadual, CreditLimit, IsActive, IsDeleted, CreatedAt)
    VALUES (@ClientC, @TenantId, 1, 'Comercial Alfa Ltda', '33344455566', '456123789', 150000.00, 1, 0, SYSUTCDATETIME());
ELSE SELECT @ClientC = Id FROM dbo.Clients WHERE TenantId=@TenantId AND CpfCnpj='33344455566';

-- Products: corporate catalog (20 items)
DECLARE @Products TABLE (Id UNIQUEIDENTIFIER, SKU NVARCHAR(60));
IF NOT EXISTS (SELECT 1 FROM dbo.Products WHERE TenantId=@TenantId)
BEGIN
    INSERT INTO dbo.Products (Id, TenantId, SKU, Barcode, Name, Description, UnitOfMeasure, Cost, Price, MarginPercent, MinStock, ControlsStock, IsActive, CreatedAt)
    VALUES
    (NEWID(), @TenantId, 'OFF-CHAIR-001', '7891000000001', 'Cadeira Executiva', 'Cadeira ergonômica executiva, base cromada', 'UN', 250.00, 650.00, 160.00, 5, 1, 1, SYSUTCDATETIME()),
    (NEWID(), @TenantId, 'OFF-DESK-001', '7891000000002', 'Mesa Diretor 180x80', 'Mesa diretor de madeira maciça', 'UN', 1200.00, 3200.00, 166.66, 2, 1, 1, SYSUTCDATETIME()),
    (NEWID(), @TenantId, 'OFF-MON-001', '7891000000003', 'Monitor 27\" IPS', 'Monitor 27 polegadas IPS 4K', 'UN', 900.00, 2300.00, 155.55, 3, 1, 1, SYSUTCDATETIME()),
    (NEWID(), @TenantId, 'OFF-LAP-001', '7891000000004', 'Notebook Corporativo i7', 'Notebook para uso corporativo', 'UN', 2500.00, 6500.00, 160.00, 5, 1, 1, SYSUTCDATETIME()),
    (NEWID(), @TenantId, 'OFF-PRN-001', '7891000000005', 'Impressora Laser', 'Impressora laser monocromática', 'UN', 400.00, 1200.00, 200.00, 2, 1, 1, SYSUTCDATETIME()),
    (NEWID(), @TenantId, 'OFF-SW-001', '7891000000006', 'Licença Office 365 (1 ano)', 'Licença corporativa anual', 'UN', 20.00, 150.00, 650.00, 0, 0, 1, SYSUTCDATETIME()),
    (NEWID(), @TenantId, 'OFF-PROJ-001','7891000000007','Projetor FullHD','Projetor para salas de reunião','UN',1500.00,4200.00,180.00,1,1,1,SYSUTCDATETIME()),
    (NEWID(), @TenantId, 'OFF-TEF-001','7891000000008','Telefone IP','Telefone IP para PABX','UN',80.00,240.00,200.00,10,1,1,SYSUTCDATETIME()),
    (NEWID(), @TenantId, 'OFF-SVR-001','7891000000009','Servidor Rack 2U','Servidor para ambiente corporativo','UN',8000.00,20000.00,150.00,1,1,1,SYSUTCDATETIME()),
    (NEWID(), @TenantId, 'OFF-NET-001','7891000000010','Switch 24 portas','Switch gerenciável 24 portas','UN',600.00,1800.00,200.00,2,1,1,SYSUTCDATETIME()),
    (NEWID(), @TenantId, 'OFF-FILE-001','7891000000011','Armário de Arquivo','Armário metálico para arquivos','UN',200.00,600.00,200.00,5,1,1,SYSUTCDATETIME()),
    (NEWID(), @TenantId, 'OFF-CAM-001','7891000000012','Câmera IP 4K','Câmera de segurança 4K','UN',350.00,950.00,171.42,4,1,1,SYSUTCDATETIME()),
    (NEWID(), @TenantId, 'OFF-LAMP-001','7891000000013','Luminária LED','Luminária para escritório','UN',30.00,90.00,200.00,20,1,1,SYSUTCDATETIME()),
    (NEWID(), @TenantId, 'OFF-UPS-001','7891000000014','Nobreak 1500VA','Proteção para servidores e rede','UN',300.00,900.00,200.00,3,1,1,SYSUTCDATETIME()),
    (NEWID(), @TenantId, 'OFF-TBL-001','7891000000015','Mesa Reunião 240x120','Mesa grande para salas de reunião','UN',1800.00,5200.00,188.88,1,1,1,SYSUTCDATETIME()),
    (NEWID(), @TenantId, 'OFF-BRD-001','7891000000016','Quadro Branco 120x90','Quadro branco para reuniões','UN',80.00,240.00,200.00,10,1,1,SYSUTCDATETIME()),
    (NEWID(), @TenantId, 'OFF-RTR-001','7891000000017','Roteador Corporativo','Roteador de borda','UN',1200.00,3600.00,200.00,2,1,1,SYSUTCDATETIME()),
    (NEWID(), @TenantId, 'OFF-SFT-001','7891000000018','Antivirus 1 ano','Licença antivirus corporativa','UN',15.00,120.00,700.00,0,0,1,SYSUTCDATETIME()),
    (NEWID(), @TenantId, 'OFF-CAB-001','7891000000019','Cabo de Rede CAT6 (100m)','Cabo padrão rede','UN',20.00,60.00,200.00,50,1,1,SYSUTCDATETIME()),
    (NEWID(), @TenantId, 'OFF-ACL-001','7891000000020','Cadeira Visitante','Cadeira para visitante','UN',120.00,360.00,200.00,10,1,1,SYSUTCDATETIME());
END

-- Capture some product ids for stock and orders
DECLARE ProdCursor CURSOR FAST_FORWARD FOR SELECT TOP 6 Id FROM dbo.Products WHERE TenantId=@TenantId ORDER BY CreatedAt;
DECLARE @pId UNIQUEIDENTIFIER;
OPEN ProdCursor;
FETCH NEXT FROM ProdCursor INTO @pId;
DECLARE @counter INT = 0;
WHILE @@FETCH_STATUS = 0
BEGIN
    SET @counter = @counter + 1;
    -- create stock movements for first 6 products across the first company
    IF NOT EXISTS (SELECT 1 FROM dbo.StockMovements WHERE ProductId = @pId AND CompanyId = @Comp1)
    BEGIN
        INSERT INTO dbo.StockMovements (Id, ProductId, CompanyId, Type, Quantity, OccurredAt, Reference, UserId, Note)
        VALUES (NEWID(), @pId, @Comp1, 1, 50 + (@counter * 10), DATEADD(day, -(@counter), SYSUTCDATETIME()), 'InitialStock', @UserId, 'Entrada inicial seed');
    END
    FETCH NEXT FROM ProdCursor INTO @pId;
END
CLOSE ProdCursor;
DEALLOCATE ProdCursor;

-- Orders: create realistic confirmed invoices and drafts
DECLARE @Order1 UNIQUEIDENTIFIER = NEWID();
DECLARE @Order2 UNIQUEIDENTIFIER = NEWID();
DECLARE @Order3 UNIQUEIDENTIFIER = NEWID();

-- Order 1 (Confirmed) - large office setup for ABC Indústria
INSERT INTO dbo.Orders (Id, TenantId, CompanyId, ClientId, CreatedAt, Status, TotalAmount, TotalTaxes, TotalDiscounts)
VALUES (@Order1, @TenantId, @Comp1, @ClientA, DATEADD(day,-20,SYSUTCDATETIME()), 1, 0.00, 0.00, 0.00);

INSERT INTO dbo.OrderItems (Id, OrderId, ProductId, Quantity, UnitPrice, Discount, Taxes, LineTotal)
SELECT NEWID(), @Order1, Id, CASE WHEN SKU LIKE 'OFF-%' THEN 2 ELSE 5 END, Price, 0.00, 0.00, (Price * CASE WHEN SKU LIKE 'OFF-%' THEN 2 ELSE 5 END)
FROM dbo.Products WHERE TenantId=@TenantId AND SKU IN ('OFF-CHAIR-001','OFF-DESK-001','OFF-MON-001');

UPDATE dbo.Orders SET TotalAmount = (SELECT ISNULL(SUM(LineTotal),0) FROM dbo.OrderItems WHERE OrderId=@Order1) WHERE Id=@Order1;

-- create accounts receivable for confirmed order
IF NOT EXISTS (SELECT 1 FROM dbo.AccountsReceivable WHERE OrderId = @Order1)
BEGIN
    INSERT INTO dbo.AccountsReceivable (Id, OrderId, CompanyId, ClientId, DueDate, Amount, RemainingAmount, Status, Description, CreatedAt)
    VALUES (NEWID(), @Order1, @Comp1, @ClientA, DATEADD(day,30,GETUTCDATE()), (SELECT TotalAmount FROM dbo.Orders WHERE Id=@Order1), (SELECT TotalAmount FROM dbo.Orders WHERE Id=@Order1), 0, 'Fatura gerada para pedido seed', SYSUTCDATETIME());
END

-- Order 2 (Draft)
INSERT INTO dbo.Orders (Id, TenantId, CompanyId, ClientId, CreatedAt, Status, TotalAmount, TotalTaxes, TotalDiscounts)
VALUES (@Order2, @TenantId, @Comp2, @ClientB, DATEADD(day,-5,SYSUTCDATETIME()), 0, 0.00, 0.00, 0.00);
INSERT INTO dbo.OrderItems (Id, OrderId, ProductId, Quantity, UnitPrice, Discount, Taxes, LineTotal)
SELECT NEWID(), @Order2, Id, 3, Price, 0.00, 0.00, (Price * 3)
FROM dbo.Products WHERE TenantId=@TenantId AND SKU IN ('OFF-PRN-001','OFF-UPS-001');
UPDATE dbo.Orders SET TotalAmount = (SELECT ISNULL(SUM(LineTotal),0) FROM dbo.OrderItems WHERE OrderId=@Order2) WHERE Id=@Order2;

-- Order 3 (Confirmed small)
INSERT INTO dbo.Orders (Id, TenantId, CompanyId, ClientId, CreatedAt, Status, TotalAmount, TotalTaxes, TotalDiscounts)
VALUES (@Order3, @TenantId, @Comp3, @ClientC, DATEADD(day,-2,SYSUTCDATETIME()), 1, 0.00, 0.00, 0.00);
INSERT INTO dbo.OrderItems (Id, OrderId, ProductId, Quantity, UnitPrice, Discount, Taxes, LineTotal)
SELECT NEWID(), @Order3, Id, 10, Price, 0.00, 0.00, (Price * 10)
FROM dbo.Products WHERE TenantId=@TenantId AND SKU = 'OFF-CAB-001';
UPDATE dbo.Orders SET TotalAmount = (SELECT ISNULL(SUM(LineTotal),0) FROM dbo.OrderItems WHERE OrderId=@Order3) WHERE Id=@Order3;

-- Accounts receivable for Order3 if confirmed
IF NOT EXISTS (SELECT 1 FROM dbo.AccountsReceivable WHERE OrderId = @Order3)
BEGIN
    INSERT INTO dbo.AccountsReceivable (Id, OrderId, CompanyId, ClientId, DueDate, Amount, RemainingAmount, Status, Description, CreatedAt)
    VALUES (NEWID(), @Order3, @Comp3, @ClientC, DATEADD(day,30,GETUTCDATE()), (SELECT TotalAmount FROM dbo.Orders WHERE Id=@Order3), (SELECT TotalAmount FROM dbo.Orders WHERE Id=@Order3), 0, 'Fatura gerada - seed', SYSUTCDATETIME());
END

-- Reports: no persistent table, reports query read from orders/items/products; ensure there are some confirmed orders across dates
-- (we already created orders with dates -20, -5, -2)

-- Final sanity selects (samples)
SELECT TOP 10 Id, Name, Cnpj, TenantId FROM dbo.Companies WHERE TenantId=@TenantId;
SELECT TOP 20 Id, Name, CpfCnpj, TenantId FROM dbo.Clients WHERE TenantId=@TenantId;
SELECT TOP 20 SKU, Name, Price, TenantId FROM dbo.Products WHERE TenantId=@TenantId;
SELECT TOP 20 Id, CompanyId, ClientId, Status, TotalAmount, TenantId FROM dbo.Orders WHERE TenantId=@TenantId ORDER BY CreatedAt DESC;
SELECT TOP 20 Id, OrderId, ProductId, Quantity, LineTotal FROM dbo.OrderItems WHERE OrderId IN (SELECT TOP 10 Id FROM dbo.Orders WHERE TenantId=@TenantId ORDER BY CreatedAt DESC);

COMMIT TRAN;

PRINT 'Seed completed for tenant ' + CONVERT(VARCHAR(36), @TenantId);

