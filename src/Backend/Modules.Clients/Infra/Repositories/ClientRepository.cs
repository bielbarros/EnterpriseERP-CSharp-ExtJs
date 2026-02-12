using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Kripton.Erp.Modules.Clients.Domain.Entities;
using Kripton.Erp.Modules.Clients.Domain.Repositories;
using Kripton.Erp.Modules.Clients.Infra.Data;
using Microsoft.EntityFrameworkCore;

namespace Kripton.Erp.Modules.Clients.Infra.Repositories
{
    public class ClientRepository : IClientRepository
    {
        private readonly ClientsDbContext _db;

        public ClientRepository(ClientsDbContext db)
        {
            _db = db;
        }

        public async Task AddAsync(Client client)
        {
            await _db.Clients.AddAsync(client);
        }

        public async Task<Client> GetByIdAsync(Guid id)
        {
            return await _db.Clients.Include(c => c.PurchaseHistories).FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<Client> GetByCpfCnpjAsync(string cpfCnpj)
        {
            var digits = new string(cpfCnpj.Where(char.IsDigit).ToArray());
            return await _db.Clients.FirstOrDefaultAsync(c => c.CpfCnpj == digits);
        }

        public async Task<IEnumerable<Client>> ListByTenantAsync(Guid tenantId)
        {
            return await _db.Clients.Where(c => c.TenantId == tenantId).ToListAsync();
        }

        public async Task UpdateAsync(Client client)
        {
            _db.Clients.Update(client);
            await Task.CompletedTask;
        }

        public async Task AddPurchaseAsync(PurchaseHistory purchase)
        {
            await _db.PurchaseHistories.AddAsync(purchase);
        }

        public async Task<IEnumerable<PurchaseHistory>> GetPurchaseHistoryAsync(Guid clientId)
        {
            return await _db.PurchaseHistories.Where(p => p.ClientId == clientId).OrderByDescending(p => p.OccurredAt).ToListAsync();
        }

        public async Task AddPaymentAsync(Payment payment)
        {
            await _db.Set<Payment>().AddAsync(payment);
        }

        public async Task<IEnumerable<Payment>> GetPaymentsAsync(Guid clientId)
        {
            return await _db.Set<Payment>().Where(p => p.ClientId == clientId).OrderByDescending(p => p.PaidAt).ToListAsync();
        }

        public async Task<decimal> GetPaymentsSumAsync(Guid clientId)
        {
            return await _db.Set<Payment>().Where(p => p.ClientId == clientId).SumAsync(p => (decimal?)p.Amount) ?? 0m;
        }

        public async Task SoftDeleteAsync(Client client)
        {
            _db.Clients.Update(client);
            await Task.CompletedTask;
        }

        public async Task SaveChangesAsync()
        {
            await _db.SaveChangesAsync();
        }
    }
}

