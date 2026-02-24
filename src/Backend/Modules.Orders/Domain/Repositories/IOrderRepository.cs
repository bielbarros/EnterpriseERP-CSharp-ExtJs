using Kripton.Erp.Modules.Orders.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Kripton.Erp.Modules.Orders.Domain.Repositories
{
    public interface IOrderRepository
    {
        Task AddAsync(Order order);
        Task<Order?> GetByIdAsync(Guid id);
        Task UpdateAsync(Order order);
        Task<IEnumerable<Order>> ListByCompanyAsync(Guid companyId);
        // List orders by tenant (useful for multi-tenant listing in the API)
        Task<IEnumerable<Order>> ListByTenantAsync(Guid tenantId);
        Task SaveChangesAsync();
    }
}

