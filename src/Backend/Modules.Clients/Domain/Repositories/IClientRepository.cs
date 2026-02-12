using Kripton.Erp.Modules.Clients.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Kripton.Erp.Modules.Clients.Domain.Repositories
{
    public interface IClientRepository
    {
        Task AddAsync(Client client);
        Task<Client> GetByIdAsync(Guid id);
        Task<Client> GetByCpfCnpjAsync(string cpfCnpj);
        Task<IEnumerable<Client>> ListByTenantAsync(Guid tenantId);
        Task UpdateAsync(Client client);
        Task AddPurchaseAsync(PurchaseHistory purchase);
        Task<IEnumerable<PurchaseHistory>> GetPurchaseHistoryAsync(Guid clientId);
        Task AddPaymentAsync(Payment payment);
        Task<IEnumerable<Payment>> GetPaymentsAsync(Guid clientId);
        Task<decimal> GetPaymentsSumAsync(Guid clientId);
        Task SoftDeleteAsync(Client client);
        Task SaveChangesAsync();
    }
}

