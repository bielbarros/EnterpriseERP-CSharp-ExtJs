using System;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Kripton.Erp.Modules.Inventory.Application.DTOs;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.Text.Encodings.Web;
using Xunit;

namespace Inventory.IntegrationTests
{
    public class InventoryIntegrationTests
    {
        private readonly HttpClient _client;

        public InventoryIntegrationTests()
        {
            var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            {
                builder.ConfigureTestServices(services =>
                {
                    // Test auth
                    services.AddAuthentication("Test")
                        .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>("Test", options => { });
                    // Replace InventoryDbContext with in-memory
                    services.RemoveAll(typeof(Microsoft.EntityFrameworkCore.DbContextOptions<Kripton.Erp.Modules.Inventory.Infra.Data.InventoryDbContext>));
                    services.AddDbContext<Kripton.Erp.Modules.Inventory.Infra.Data.InventoryDbContext>(opts =>
                        opts.UseInMemoryDatabase("TestInventoryDb"));
                });
            });

            _client = factory.CreateClient();
        }

        [Fact]
        public async Task AddMovementAndGetBalance()
        {
            var dto = new CreateStockMovementDto
            {
                ProductId = Guid.NewGuid(),
                CompanyId = Guid.NewGuid(),
                Type = "Entry",
                Quantity = 50m
            };

            var res = await _client.PostAsJsonAsync("/api/v1/Stock/movements", dto);
            res.EnsureSuccessStatusCode();

            var balanceRes = await _client.GetAsync($"/api/v1/Stock/products/{dto.ProductId}/company/{dto.CompanyId}/balance");
            balanceRes.EnsureSuccessStatusCode();
            var json = await balanceRes.Content.ReadFromJsonAsync<dynamic>();
            Assert.Equal(50m, (decimal)json.balance);
        }
    }

    public class TestAuthHandler : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        public TestAuthHandler(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder, ISystemClock clock)
            : base(options, logger, encoder, clock) { }

        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            var claims = new[] { new Claim(ClaimTypes.Name, "testuser"), new Claim(ClaimTypes.Role, "Admin") };
            var identity = new ClaimsIdentity(claims, "Test");
            var principal = new ClaimsPrincipal(identity);
            var ticket = new AuthenticationTicket(principal, "Test");
            return Task.FromResult(AuthenticateResult.Success(ticket));
        }
    }
}

