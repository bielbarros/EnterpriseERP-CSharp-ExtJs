using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Kripton.Erp.Modules.Products.Domain.Entities;
using Kripton.Erp.Modules.Products.Domain.Repositories;
using Kripton.Erp.Modules.Products.Infra.Data;
using Microsoft.EntityFrameworkCore;

namespace Kripton.Erp.Modules.Products.Infra.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly ProductsDbContext _db;

        public ProductRepository(ProductsDbContext db)
        {
            _db = db;
        }

        public async Task AddAsync(Product product)
        {
            await _db.Products.AddAsync(product);
        }

        public async Task<Product?> GetByIdAsync(Guid id)
        {
            return await _db.Products.Include(p => p.Category).Include(p => p.Brand).FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Product?> GetBySkuAsync(string sku)
        {
            return await _db.Products.FirstOrDefaultAsync(p => p.SKU == sku);
        }

        public async Task<IEnumerable<Product>> ListByTenantAsync(Guid tenantId)
        {
            return await _db.Products.Where(p => p.TenantId == tenantId).ToListAsync();
        }

        public async Task UpdateAsync(Product product)
        {
            _db.Products.Update(product);
            await Task.CompletedTask;
        }

        public async Task AddPriceHistoryAsync(ProductPriceHistory history)
        {
            await _db.ProductPriceHistories.AddAsync(history);
        }

        public async Task<IEnumerable<ProductPriceHistory>> GetPriceHistoryAsync(Guid productId)
        {
            return await _db.ProductPriceHistories.Where(h => h.ProductId == productId).OrderByDescending(h => h.ChangedAt).ToListAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _db.SaveChangesAsync();
        }
    }
}

