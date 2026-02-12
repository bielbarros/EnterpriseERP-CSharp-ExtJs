using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Kripton.Erp.Modules.Inventory.Application.DTOs;
using Kripton.Erp.Modules.Inventory.Application.Services.Interfaces;
using Kripton.Erp.Modules.Inventory.Domain.Repositories;
using Kripton.Erp.Modules.Inventory.Domain.Entities;

namespace Kripton.Erp.Modules.Inventory.Application.Services
{
    public class InventoryService : IInventoryService
    {
        private readonly IStockRepository _repo;

        public InventoryService(IStockRepository repo)
        {
            _repo = repo;
        }

        public async Task<StockMovementDto> AddMovementAsync(CreateStockMovementDto dto)
        {
            if (dto.Quantity <= 0) throw new Kripton.Erp.Common.Exceptions.BusinessException("Quantidade deve ser maior que zero.");

            if (!Enum.TryParse<StockMovementType>(dto.Type, true, out var type))
                throw new Kripton.Erp.Common.Exceptions.BusinessException("Tipo de movimento inválido.");

            // Validate exit stock if necessary (business rule: don't allow negative unless adjustment)
            if (type == StockMovementType.Exit)
            {
                var current = await _repo.GetStockLevelAsync(dto.ProductId, dto.CompanyId);
                if (current - dto.Quantity < 0) throw new Kripton.Erp.Common.Exceptions.BusinessException("Saldo insuficiente para saída.");
            }

            var movement = new StockMovement
            {
                ProductId = dto.ProductId,
                CompanyId = dto.CompanyId,
                Type = type,
                Quantity = type == StockMovementType.Exit ? dto.Quantity : dto.Quantity,
                Reference = dto.Reference,
                UserId = dto.UserId,
                Note = dto.Note,
                OccurredAt = DateTime.UtcNow
            };

            await _repo.AddMovementAsync(movement);
            await _repo.SaveChangesAsync();

            return new StockMovementDto
            {
                Id = movement.Id,
                ProductId = movement.ProductId,
                CompanyId = movement.CompanyId,
                Type = movement.Type.ToString(),
                Quantity = movement.Quantity,
                OccurredAt = movement.OccurredAt,
                Reference = movement.Reference,
                UserId = movement.UserId,
                Note = movement.Note
            };
        }

        public async Task<decimal> GetStockLevelAsync(Guid productId, Guid companyId)
        {
            return await _repo.GetStockLevelAsync(productId, companyId);
        }

        public async Task<IEnumerable<StockMovementDto>> GetMovementsAsync(Guid productId, Guid companyId, DateTime? from = null, DateTime? to = null)
        {
            var list = await _repo.GetMovementsAsync(productId, companyId, from, to);
            return list.Select(m => new StockMovementDto
            {
                Id = m.Id,
                ProductId = m.ProductId,
                CompanyId = m.CompanyId,
                Type = m.Type.ToString(),
                Quantity = m.Quantity,
                OccurredAt = m.OccurredAt,
                Reference = m.Reference,
                UserId = m.UserId,
                Note = m.Note
            });
        }
    }
}

