using System.Threading.Tasks;
using Kripton.Erp.Modules.Inventory.Application.Services.Interfaces;
using Kripton.Erp.Modules.Inventory.Application.DTOs;

namespace Orders.Tests.Mocks.Inventory
{
    public class MockInventory : IInventoryService
    {
        public Task<StockMovementDto> AddMovementAsync(CreateStockMovementDto dto)
        {
            // simulate success
            var res = new StockMovementDto
            {
                Id = System.Guid.NewGuid(),
                ProductId = dto.ProductId,
                CompanyId = dto.CompanyId,
                Type = dto.Type,
                Quantity = dto.Quantity,
                OccurredAt = System.DateTime.UtcNow,
                Reference = dto.Reference,
                UserId = dto.UserId,
                Note = dto.Note
            };
            return Task.FromResult(res);
        }

        public Task<decimal> GetStockLevelAsync(System.Guid productId, System.Guid companyId)
        {
            return Task.FromResult(1000m); // always enough
        }

        public Task<System.Collections.Generic.IEnumerable<StockMovementDto>> GetMovementsAsync(System.Guid productId, System.Guid companyId, System.DateTime? from = null, System.DateTime? to = null)
        {
            return Task.FromResult((System.Collections.Generic.IEnumerable<StockMovementDto>)new System.Collections.Generic.List<StockMovementDto>());
        }
    }
}

