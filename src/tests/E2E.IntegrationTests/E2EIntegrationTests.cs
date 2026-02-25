using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Kripton.Erp.Modules.Clients.Application.DTOs;
using Kripton.Erp.Modules.Products.Application.DTOs;
using Kripton.Erp.Modules.Orders.Application.DTOs;
using Kripton.Erp.Modules.Inventory.Application.DTOs;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.Text.Encodings.Web;
using Xunit;

namespace E2E.IntegrationTests
{
    public class E2ETests
    {
        private readonly HttpClient _client;

        public E2ETests()
        {
            var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            {
                builder.ConfigureTestServices(services =>
                {
                    // Test auth
                    services.AddAuthentication("Test")
                        .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>("Test", options => { });

                    // Replace DbContexts with in-memory ones for Products, Clients, Inventory, Orders, Finance
                    services.RemoveAll(typeof(Microsoft.EntityFrameworkCore.DbContextOptions<Kripton.Erp.Modules.Products.Infra.Data.ProductsDbContext>));
                    services.AddDbContext<Kripton.Erp.Modules.Products.Infra.Data.ProductsDbContext>(opts => opts.UseInMemoryDatabase("E2EProducts"));

                    services.RemoveAll(typeof(Microsoft.EntityFrameworkCore.DbContextOptions<Kripton.Erp.Modules.Clients.Infra.Data.ClientsDbContext>));
                    services.AddDbContext<Kripton.Erp.Modules.Clients.Infra.Data.ClientsDbContext>(opts => opts.UseInMemoryDatabase("E2EClients"));

                    services.RemoveAll(typeof(Microsoft.EntityFrameworkCore.DbContextOptions<Kripton.Erp.Modules.Inventory.Infra.Data.InventoryDbContext>));
                    services.AddDbContext<Kripton.Erp.Modules.Inventory.Infra.Data.InventoryDbContext>(opts => opts.UseInMemoryDatabase("E2EInventory"));

                    services.RemoveAll(typeof(Microsoft.EntityFrameworkCore.DbContextOptions<Kripton.Erp.Modules.Orders.Infra.Data.OrdersDbContext>));
                    services.AddDbContext<Kripton.Erp.Modules.Orders.Infra.Data.OrdersDbContext>(opts => opts.UseInMemoryDatabase("E2EOrders"));

                    services.RemoveAll(typeof(Microsoft.EntityFrameworkCore.DbContextOptions<Kripton.Erp.Modules.Finance.Infra.Data.FinanceDbContext>));
                    services.AddDbContext<Kripton.Erp.Modules.Finance.Infra.Data.FinanceDbContext>(opts => opts.UseInMemoryDatabase("E2EFinance"));
                });
            });

            _client = factory.CreateClient();
        }

        [Fact]
        public async Task FullOrderFlow_CreatesStockMovements_And_AR()
        {
            var tenantId = Guid.NewGuid();
            var companyId = Guid.NewGuid();

            // Create client
            var clientDto = new CreateClientDto { TenantId = tenantId, Name = "E2E Cliente", CpfCnpj = "11144477735", IsLegalPerson = false, CreditLimit = 1000m };
            var resClient = await _client.PostAsJsonAsync("/api/v1/Clients", clientDto);
            resClient.EnsureSuccessStatusCode();
            var createdClient = await resClient.Content.ReadFromJsonAsync<ClientDto>();

            // Create product
            var prodDto = new CreateProductDto { TenantId = tenantId, SKU = "E2E-SKU", Barcode = "0123456789012", Name = "E2E Produto", Cost = 10m, Price = 20m };
            var resProd = await _client.PostAsJsonAsync("/api/v1/Products", prodDto);
            resProd.EnsureSuccessStatusCode();
            var createdProd = await resProd.Content.ReadFromJsonAsync<ProductDto>();

            // Add stock entry
            var entry = new CreateStockMovementDto { ProductId = createdProd.Id, CompanyId = companyId, Type = "Entry", Quantity = 10m };
            var resEntry = await _client.PostAsJsonAsync("/api/v1/Stock/movements", entry);
            resEntry.EnsureSuccessStatusCode();

            // Create order
            var orderDto = new CreateOrderDto
            {
                TenantId = tenantId,
                CompanyId = companyId,
                ClientId = createdClient.Id,
                Items = new System.Collections.Generic.List<CreateOrderItemDto>
                {
                    new CreateOrderItemDto { ProductId = createdProd.Id, Quantity = 2m, UnitPrice = createdProd.Price, Discount = 0m, Taxes = 0m }
                }
            };
            var resOrder = await _client.PostAsJsonAsync("/api/v1/Orders", orderDto);
            resOrder.EnsureSuccessStatusCode();
            var createdOrder = await resOrder.Content.ReadFromJsonAsync<OrderDto>();

            // Confirm order
            var resConfirm = await _client.PostAsync($"/api/v1/Orders/{createdOrder.Id}/confirm", null);
            resConfirm.EnsureSuccessStatusCode();

            // Check stock balance (should be 8)
            var balRes = await _client.GetAsync($"/api/v1/Stock/products/{createdProd.Id}/company/{companyId}/balance");
            balRes.EnsureSuccessStatusCode();
            var balJson = await balRes.Content.ReadFromJsonAsync<dynamic>();
            Assert.Equal(8m, (decimal)balJson.balance);

            // Check accounts receivable by order
            var arRes = await _client.GetAsync($"/api/v1/Finance/accounts/order/{createdOrder.Id}");
            arRes.EnsureSuccessStatusCode();
            var arJson = await arRes.Content.ReadFromJsonAsync<dynamic[]>();
            Assert.NotEmpty(arJson);
            // sum amounts equals order total
            decimal sum = 0;
            foreach (var a in arJson) sum += (decimal)a.amount;
            Assert.Equal(createdOrder.TotalAmount, sum);
        }
    }

    // Test auth handler (same as used elsewhere)
    public class TestAuthHandler : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        public TestAuthHandler(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder, ISystemClock clock)
            : base(options, logger, encoder, clock) { }

        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            var claims = new[] { new Claim(ClaimTypes.NameIdentifier, Guid.NewGuid().ToString()), new Claim(ClaimTypes.Name, "e2euser"), new Claim(ClaimTypes.Role, "Admin") };
            var identity = new ClaimsIdentity(claims, "Test");
            var principal = new ClaimsPrincipal(identity);
            var ticket = new AuthenticationTicket(principal, "Test");
            return Task.FromResult(AuthenticateResult.Success(ticket));
        }
    }
}

