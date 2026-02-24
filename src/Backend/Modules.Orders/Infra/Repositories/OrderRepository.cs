using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Kripton.Erp.Modules.Orders.Domain.Entities;
using Kripton.Erp.Modules.Orders.Domain.Repositories;
using Kripton.Erp.Modules.Orders.Infra.Data;
using Microsoft.EntityFrameworkCore;

namespace Kripton.Erp.Modules.Orders.Infra.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly OrdersDbContext _db;

        public OrderRepository(OrdersDbContext db)
        {
            _db = db;
        }

        public async Task AddAsync(Order order)
        {
            await _db.Orders.AddAsync(order);
        }

        public async Task<Order?> GetByIdAsync(Guid id)
        {
            return await _db.Orders
                .Include(o => o.Items)
                .Include(o => o.Payments)
                .FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task UpdateAsync(Order order)
        {
            _db.Orders.Update(order);
            await Task.CompletedTask;
        }

        public async Task<IEnumerable<Order>> ListByCompanyAsync(Guid companyId)
        {
            return await _db.Orders.Where(o => o.CompanyId == companyId).ToListAsync();
        }

        public async Task<IEnumerable<Order>> ListByTenantAsync(Guid tenantId)
        {
            return await _db.Orders.Where(o => o.TenantId == tenantId).ToListAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _db.SaveChangesAsync();
        }
    }
}

