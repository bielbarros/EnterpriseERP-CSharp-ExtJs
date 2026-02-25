using System;
using System.Threading.Tasks;
using Kripton.Erp.Modules.Inventory.Application.Services;
using Kripton.Erp.Modules.Inventory.Infra.Data;
using Kripton.Erp.Modules.Inventory.Infra.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Inventory.Tests
{
    public class InventoryServiceTests
    {
        private InventoryDbContext CreateDb()
        {
            var options = new DbContextOptionsBuilder<InventoryDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new InventoryDbContext(options);
        }

        [Fact]
        public async Task EntryIncreasesBalance_ExitDecreasesBalance_ExitInsufficientThrows()
        {
            var db = CreateDb();
            var repo = new Kripton.Erp.Modules.Inventory.Infra.Repositories.StockRepository(db);
            var service = new InventoryService(repo);

            var productId = Guid.NewGuid();
            var companyId = Guid.NewGuid();

            // initial entry 100
            var entry = new Kripton.Erp.Modules.Inventory.Application.DTOs.CreateStockMovementDto
            {
                ProductId = productId,
                CompanyId = companyId,
                Type = "Entry",
                Quantity = 100m
            };
            await service.AddMovementAsync(entry);
            var balance = await service.GetStockLevelAsync(productId, companyId);
            Assert.Equal(100m, balance);

            // exit 30
            var exit = new Kripton.Erp.Modules.Inventory.Application.DTOs.CreateStockMovementDto
            {
                ProductId = productId,
                CompanyId = companyId,
                Type = "Exit",
                Quantity = 30m
            };
            await service.AddMovementAsync(exit);
            balance = await service.GetStockLevelAsync(productId, companyId);
            Assert.Equal(70m, balance);

            // exit too large should throw
            var exitTooLarge = new Kripton.Erp.Modules.Inventory.Application.DTOs.CreateStockMovementDto
            {
                ProductId = productId,
                CompanyId = companyId,
                Type = "Exit",
                Quantity = 100m
            };
            await Assert.ThrowsAsync<Kripton.Erp.Common.Exceptions.BusinessException>(() => service.AddMovementAsync(exitTooLarge));
        }
    }
}

