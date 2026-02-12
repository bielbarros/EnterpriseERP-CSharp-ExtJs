using Kripton.Erp.Modules.Inventory.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Kripton.Erp.Modules.Inventory.Domain.Repositories
{
    public interface IStockRepository
    {
        Task AddMovementAsync(StockMovement movement);
        Task<IEnumerable<StockMovement>> GetMovementsAsync(Guid productId, Guid companyId, DateTime? from = null, DateTime? to = null);
        Task<decimal> GetStockLevelAsync(Guid productId, Guid companyId);
        Task SaveChangesAsync();
    }
}

