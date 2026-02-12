using Kripton.Erp.Modules.Products.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Kripton.Erp.Modules.Products.Domain.Repositories
{
    public interface IProductRepository
    {
        Task AddAsync(Product product);
        Task<Product?> GetByIdAsync(Guid id);
        Task<Product?> GetBySkuAsync(string sku);
        Task<IEnumerable<Product>> ListByTenantAsync(Guid tenantId);
        Task UpdateAsync(Product product);
        Task AddPriceHistoryAsync(ProductPriceHistory history);
        Task<IEnumerable<ProductPriceHistory>> GetPriceHistoryAsync(Guid productId);
        Task SaveChangesAsync();
    }
}

