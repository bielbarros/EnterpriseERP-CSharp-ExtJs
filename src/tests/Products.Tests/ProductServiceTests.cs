using System;
using System.Threading.Tasks;
using Kripton.Erp.Modules.Products.Application.Services;
using Kripton.Erp.Modules.Products.Application.Services.Interfaces;
using Kripton.Erp.Modules.Products.Infra.Data;
using Kripton.Erp.Modules.Products.Infra.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Products.Tests
{
    public class ProductServiceTests
    {
        private ProductsDbContext CreateDb()
        {
            var options = new DbContextOptionsBuilder<ProductsDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new ProductsDbContext(options);
        }

        [Fact]
        public async Task CreateProduct_And_ChangePrice_CreatesHistory()
        {
            var db = CreateDb();
            var repo = new ProductRepository(db);
            var service = new ProductService(repo);

            var dto = new Kripton.Erp.Modules.Products.Application.DTOs.CreateProductDto
            {
                TenantId = Guid.NewGuid(),
                SKU = "SKU-001",
                Barcode = "1234567890123",
                Name = "Produto Teste",
                Cost = 10m,
                Price = 20m
            };

            var created = await service.CreateAsync(dto);
            Assert.NotNull(created);
            Assert.Equal("SKU-001", created.SKU);

            var changeDto = new Kripton.Erp.Modules.Products.Application.DTOs.ChangePriceDto
            {
                NewPrice = 25m,
                NewCost = 11m,
                ChangedByUserId = Guid.NewGuid(),
                Reason = "Reajuste"
            };

            await service.ChangePriceAsync(created.Id, changeDto);

            var history = new System.Collections.Generic.List<Kripton.Erp.Modules.Products.Application.DTOs.ProductPriceHistoryDto>(await service.GetPriceHistoryAsync(created.Id));
            Assert.Single(history);
            Assert.Equal(20m, history[0].OldPrice);
            Assert.Equal(25m, history[0].NewPrice);
        }
    }
}

