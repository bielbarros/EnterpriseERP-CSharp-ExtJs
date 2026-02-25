using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Kripton.Erp.Modules.Clients.Application.DTOs;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Xunit;

namespace Clients.IntegrationTests
{
    public class ClientsIntegrationTests
    {
        private readonly HttpClient _client;

        public ClientsIntegrationTests()
        {
            var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            {
                builder.ConfigureTestServices(services =>
                {
                    services.AddAuthentication("Test")
                        .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>("Test", options => { });
                    services.AddAuthorization(options =>
                    {
                        options.AddPolicy("TestPolicy", policy => policy.RequireAuthenticatedUser());
                    });
                });
            });

            _client = factory.CreateClient();
        }

        [Fact]
        public async Task CreateClient_And_AddPurchase_BlockWhenOverLimit()
        {
            var tenantId = Guid.NewGuid();
            var dto = new CreateClientDto
            {
                TenantId = tenantId,
                Name = "Maria",
                CpfCnpj = "11144477735",
                IsLegalPerson = false,
                CreditLimit = 100m
            };

            var res = await _client.PostAsJsonAsync("/api/v1/Clients", dto);
            res.EnsureSuccessStatusCode();
            var created = await res.Content.ReadFromJsonAsync<ClientDto>();
            Assert.NotNull(created);

            // first purchase within limit
            var p1 = new PurchaseDto { Amount = 50m, Description = "Compra1" };
            var res2 = await _client.PostAsJsonAsync($"/api/v1/Clients/{created.Id}/purchases", p1);
            Assert.Equal(System.Net.HttpStatusCode.NoContent, res2.StatusCode);

            // purchase exceeding limit
            var p2 = new PurchaseDto { Amount = 60m, Description = "Compra2" };
            var res3 = await _client.PostAsJsonAsync($"/api/v1/Clients/{created.Id}/purchases", p2);
            Assert.True((int)res3.StatusCode >= 400);
        }
    }

    // Simple auth handler for tests - always authenticates as a test user
    public class TestAuthHandler : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        public TestAuthHandler(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder, ISystemClock clock)
            : base(options, logger, encoder, clock)
        {
        }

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

