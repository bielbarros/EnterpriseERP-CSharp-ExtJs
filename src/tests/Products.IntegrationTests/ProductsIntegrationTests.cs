using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Kripton.Erp.Modules.Products.Application.DTOs;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace Products.IntegrationTests
{
    public class ProductsIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public ProductsIntegrationTests(WebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task CreateProduct_ChangePrice_GetHistory()
        {
            var dto = new CreateProductDto
            {
                TenantId = Guid.NewGuid(),
                SKU = "INT-SKU-001",
                Barcode = "1234567890123",
                Name = "Produto Int",
                Cost = 50m,
                Price = 75m
            };

            var res = await _client.PostAsJsonAsync("/api/v1/Products", dto);
            res.EnsureSuccessStatusCode();
            var created = await res.Content.ReadFromJsonAsync<ProductDto>();
            Assert.NotNull(created);

            var change = new ChangePriceDto { NewPrice = 80m, NewCost = 52m, Reason = "Promo" };
            var res2 = await _client.PostAsJsonAsync($"/api/v1/Products/{created.Id}/change-price", change);
            Assert.Equal(System.Net.HttpStatusCode.NoContent, res2.StatusCode);

            var res3 = await _client.GetAsync($"/api/v1/Products/{created.Id}/price-history");
            res3.EnsureSuccessStatusCode();
            var hist = await res3.Content.ReadFromJsonAsync<ProductPriceHistoryDto[]>();
            Assert.NotEmpty(hist);
        }
    }
}

