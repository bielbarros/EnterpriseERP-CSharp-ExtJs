using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Kripton.Erp.Modules.Inventory.Domain.Entities;
using Kripton.Erp.Modules.Inventory.Domain.Repositories;
using Kripton.Erp.Modules.Inventory.Infra.Data;
using Microsoft.EntityFrameworkCore;

namespace Kripton.Erp.Modules.Inventory.Infra.Repositories
{
    public class StockRepository : IStockRepository
    {
        private readonly InventoryDbContext _db;

        public StockRepository(InventoryDbContext db)
        {
            _db = db;
        }

        public async Task AddMovementAsync(StockMovement movement)
        {
            await _db.StockMovements.AddAsync(movement);
        }

        public async Task<IEnumerable<StockMovement>> GetMovementsAsync(Guid productId, Guid companyId, DateTime? from = null, DateTime? to = null)
        {
            var q = _db.StockMovements.AsQueryable().Where(m => m.ProductId == productId && m.CompanyId == companyId);
            if (from.HasValue) q = q.Where(m => m.OccurredAt >= from.Value);
            if (to.HasValue) q = q.Where(m => m.OccurredAt <= to.Value);
            return await q.OrderByDescending(m => m.OccurredAt).ToListAsync();
        }

        public async Task<decimal> GetStockLevelAsync(Guid productId, Guid companyId)
        {
            var list = await _db.StockMovements.Where(m => m.ProductId == productId && m.CompanyId == companyId).ToListAsync();
            decimal total = 0m;
            foreach (var m in list)
            {
                switch (m.Type)
                {
                    case StockMovementType.Entry:
                        total += m.Quantity;
                        break;
                    case StockMovementType.Exit:
                        total -= m.Quantity;
                        break;
                    case StockMovementType.Adjustment:
                        total += m.Quantity; // adjustments can be positive or negative
                        break;
                }
            }
            return total;
        }

        public async Task SaveChangesAsync()
        {
            await _db.SaveChangesAsync();
        }
    }
}

