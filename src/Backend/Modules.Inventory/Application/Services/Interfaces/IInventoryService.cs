using Kripton.Erp.Modules.Inventory.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Kripton.Erp.Modules.Inventory.Application.Services.Interfaces
{
    public interface IInventoryService
    {
        Task<StockMovementDto> AddMovementAsync(CreateStockMovementDto dto);
        Task<decimal> GetStockLevelAsync(Guid productId, Guid companyId);
        Task<IEnumerable<StockMovementDto>> GetMovementsAsync(Guid productId, Guid companyId, DateTime? from = null, DateTime? to = null);
    }
}

