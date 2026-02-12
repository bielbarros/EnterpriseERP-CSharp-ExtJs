using Kripton.Erp.Modules.Products.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Kripton.Erp.Modules.Products.Application.Services.Interfaces
{
    public interface IProductService
    {
        Task<ProductDto> CreateAsync(CreateProductDto dto);
        Task<ProductDto?> GetByIdAsync(Guid id);
        Task<IEnumerable<ProductDto>> ListByTenantAsync(Guid tenantId);
        Task UpdateAsync(Guid id, UpdateProductDto dto);
        Task ChangePriceAsync(Guid id, ChangePriceDto dto);
        Task<IEnumerable<ProductPriceHistoryDto>> GetPriceHistoryAsync(Guid productId);
    }
}

