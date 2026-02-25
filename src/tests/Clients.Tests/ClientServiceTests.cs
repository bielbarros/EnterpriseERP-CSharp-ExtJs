using System;
using System.Linq;
using System.Threading.Tasks;
using Kripton.Erp.Modules.Clients.Application.Services;
using Kripton.Erp.Modules.Clients.Application.Services.Interfaces;
using Kripton.Erp.Modules.Clients.Domain.Entities;
using Kripton.Erp.Modules.Clients.Infra.Data;
using Kripton.Erp.Modules.Clients.Infra.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Clients.Tests
{
    public class ClientServiceTests
    {
        private ClientsDbContext CreateDb()
        {
            var options = new DbContextOptionsBuilder<ClientsDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new ClientsDbContext(options);
        }

        [Fact]
        public async Task Create_PhysicalClient_Works_And_AddPurchase()
        {
            var db = CreateDb();
            var repo = new ClientRepository(db);
            var service = new ClientService(repo);

            var tenantId = Guid.NewGuid();
            var dto = new Kripton.Erp.Modules.Clients.Application.DTOs.CreateClientDto
            {
                TenantId = tenantId,
                Name = "João Silva",
                CpfCnpj = "11144477735", // valid CPF
                InscricaoEstadual = null,
                CreditLimit = 1000m,
                IsLegalPerson = false
            };

            var created = await service.CreateAsync(dto);
            Assert.NotNull(created);
            Assert.Equal("João Silva", created.Name);

            await service.AddPurchaseAsync(created.Id, new Kripton.Erp.Modules.Clients.Application.DTOs.PurchaseDto { Amount = 200m, Description = "Compra A" });

            var history = await service.GetPurchaseHistoryAsync(created.Id);
            Assert.Single(history);
            Assert.Equal(200m, history.First().Amount);
        }

        [Fact]
        public async Task Create_LegalClient_InvalidCnpj_Throws()
        {
            var db = CreateDb();
            var repo = new ClientRepository(db);
            var service = new ClientService(repo);

            var dto = new Kripton.Erp.Modules.Clients.Application.DTOs.CreateClientDto
            {
                TenantId = Guid.NewGuid(),
                Name = "Empresa X",
                CpfCnpj = "00.000.000/0000-00", // invalid CNPJ
                IsLegalPerson = true
            };

            await Assert.ThrowsAsync<ArgumentException>(() => service.CreateAsync(dto));
        }
    }
}

