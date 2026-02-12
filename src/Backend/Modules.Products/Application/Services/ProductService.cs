using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Kripton.Erp.Modules.Products.Application.DTOs;
using Kripton.Erp.Modules.Products.Application.Services.Interfaces;
using Kripton.Erp.Modules.Products.Domain.Repositories;
using Kripton.Erp.Modules.Products.Domain.Entities;

namespace Kripton.Erp.Modules.Products.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repo;

        public ProductService(IProductRepository repo)
        {
            _repo = repo;
        }

        public async Task<ProductDto> CreateAsync(CreateProductDto dto)
        {
            var existing = await _repo.GetBySkuAsync(dto.SKU);
            if (existing != null) throw new Kripton.Erp.Common.Exceptions.BusinessException("SKU já existente.");

            var product = new Product
            {
                TenantId = dto.TenantId,
                SKU = dto.SKU,
                Barcode = dto.Barcode,
                Name = dto.Name,
                Description = dto.Description,
                CategoryId = dto.CategoryId,
                BrandId = dto.BrandId,
                UnitOfMeasure = dto.UnitOfMeasure,
                Cost = dto.Cost,
                Price = dto.Price,
                MarginPercent = dto.MarginPercent ?? PriceCalculationService.CalculateMarginPercent(dto.Cost, dto.Price),
                MinStock = dto.MinStock,
                ControlsStock = dto.ControlsStock,
                IsActive = true
            };

            await _repo.AddAsync(product);
            await _repo.SaveChangesAsync();

            return new ProductDto
            {
                Id = product.Id,
                TenantId = product.TenantId,
                SKU = product.SKU,
                Barcode = product.Barcode,
                Name = product.Name,
                Description = product.Description,
                CategoryId = product.CategoryId,
                BrandId = product.BrandId,
                UnitOfMeasure = product.UnitOfMeasure,
                Cost = product.Cost,
                Price = product.Price,
                MarginPercent = product.MarginPercent,
                MinStock = product.MinStock,
                ControlsStock = product.ControlsStock,
                IsActive = product.IsActive
            };
        }

        public async Task<ProductDto?> GetByIdAsync(Guid id)
        {
            var p = await _repo.GetByIdAsync(id);
            if (p == null) return null;
            return Map(p);
        }

        public async Task<IEnumerable<ProductDto>> ListByTenantAsync(Guid tenantId)
        {
            var list = await _repo.ListByTenantAsync(tenantId);
            return list.Select(Map);
        }

        public async Task UpdateAsync(Guid id, UpdateProductDto dto)
        {
            var p = await _repo.GetByIdAsync(id);
            if (p == null) throw new Kripton.Erp.Common.Exceptions.BusinessException("Produto não encontrado.");

            p.Barcode = dto.Barcode;
            p.Name = dto.Name;
            p.Description = dto.Description;
            p.CategoryId = dto.CategoryId;
            p.BrandId = dto.BrandId;
            p.UnitOfMeasure = dto.UnitOfMeasure;
            p.Cost = dto.Cost;
            p.MinStock = dto.MinStock;
            p.ControlsStock = dto.ControlsStock;
            p.UpdatedAt = DateTime.UtcNow;

            if (dto.MarginPercent.HasValue)
            {
                p.MarginPercent = dto.MarginPercent.Value;
                p.Price = PriceCalculationService.CalculatePriceFromMargin(p.Cost, p.MarginPercent);
            }
            else
            {
                p.Price = dto.Price;
                p.MarginPercent = PriceCalculationService.CalculateMarginPercent(p.Cost, p.Price);
            }

            await _repo.UpdateAsync(p);
            await _repo.SaveChangesAsync();
        }

        public async Task ChangePriceAsync(Guid id, ChangePriceDto dto)
        {
            var p = await _repo.GetByIdAsync(id);
            if (p == null) throw new Kripton.Erp.Common.Exceptions.BusinessException("Produto não encontrado.");

            var oldPrice = p.Price;
            var oldCost = p.Cost;
            if (dto.NewCost.HasValue) p.Cost = dto.NewCost.Value;
            p.Price = dto.NewPrice;
            p.MarginPercent = PriceCalculationService.CalculateMarginPercent(p.Cost, p.Price);
            p.UpdatedAt = DateTime.UtcNow;

            var history = new ProductPriceHistory
            {
                ProductId = p.Id,
                OldPrice = oldPrice,
                NewPrice = p.Price,
                OldCost = oldCost,
                NewCost = p.Cost,
                ChangedByUserId = dto.ChangedByUserId,
                Reason = dto.Reason
            };

            await _repo.AddPriceHistoryAsync(history);
            await _repo.UpdateAsync(p);
            await _repo.SaveChangesAsync();
        }

        public async Task<IEnumerable<ProductPriceHistoryDto>> GetPriceHistoryAsync(Guid productId)
        {
            var list = await _repo.GetPriceHistoryAsync(productId);
            return list.Select(h => new ProductPriceHistoryDto
            {
                Id = h.Id,
                ProductId = h.ProductId,
                OldPrice = h.OldPrice,
                NewPrice = h.NewPrice,
                OldCost = h.OldCost,
                NewCost = h.NewCost,
                ChangedByUserId = h.ChangedByUserId,
                ChangedAt = h.ChangedAt,
                Reason = h.Reason
            });
        }

        private static ProductDto Map(Product p) => new ProductDto
        {
            Id = p.Id,
            TenantId = p.TenantId,
            SKU = p.SKU,
            Barcode = p.Barcode,
            Name = p.Name,
            Description = p.Description,
            CategoryId = p.CategoryId,
            BrandId = p.BrandId,
            UnitOfMeasure = p.UnitOfMeasure,
            Cost = p.Cost,
            Price = p.Price,
            MarginPercent = p.MarginPercent,
            MinStock = p.MinStock,
            ControlsStock = p.ControlsStock,
            IsActive = p.IsActive
        };
    }
}

