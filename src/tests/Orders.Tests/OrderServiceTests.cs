using System;
using System.Threading.Tasks;
using Kripton.Erp.Modules.Orders.Application.Services;
using Kripton.Erp.Modules.Orders.Infra.Repositories;
using Kripton.Erp.Modules.Orders.Infra.Data;
using Kripton.Erp.Modules.Inventory.Application.Services.Interfaces;
using Kripton.Erp.Modules.Finance.Infra.Data;
using Kripton.Erp.Modules.Finance.Infra.Repositories;
using Kripton.Erp.Modules.Finance.Application.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Orders.Tests
{
    public class OrderServiceTests
    {
        private OrdersDbContext CreateOrdersDb()
        {
            var opts = new DbContextOptionsBuilder<OrdersDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
            return new OrdersDbContext(opts);
        }

        private IInventoryService CreateMockInventory()
        {
            return new Orders.Tests.Mocks.Inventory.MockInventory();
        }

        private FinanceDbContext CreateFinanceDb()
        {
            var opts = new DbContextOptionsBuilder<FinanceDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
            return new FinanceDbContext(opts);
        }

        [Fact]
        public async Task ConfirmOrder_CreatesAccountsReceivable()
        {
            var ordersDb = CreateOrdersDb();
            var repo = new Kripton.Erp.Modules.Orders.Infra.Repositories.OrderRepository(ordersDb);

            var order = new Kripton.Erp.Modules.Orders.Domain.Entities.Order
            {
                CompanyId = Guid.NewGuid(),
                ClientId = Guid.NewGuid(),
                TenantId = Guid.NewGuid()
            };
            order.Items.Add(new Kripton.Erp.Modules.Orders.Domain.Entities.OrderItem { ProductId = Guid.NewGuid(), Quantity = 1, UnitPrice = 100m, LineTotal = 100m });
            order.TotalAmount = 100m;

            await repo.AddAsync(order);
            await repo.SaveChangesAsync();

            var mockInventory = CreateMockInventory();

            var financeDb = CreateFinanceDb();
            var arRepo = new AccountsReceivableRepository(financeDb);
            var arService = new AccountsReceivableService(arRepo);

            var service = new OrderService(repo, mockInventory, arService);

            await service.ConfirmOrderAsync(order.Id, Guid.NewGuid());

            var ar = await arRepo.GetByOrderIdAsync(order.Id);
            Assert.NotNull(ar);
            Assert.Equal(100m, ar.Amount);
        }
    }
}

