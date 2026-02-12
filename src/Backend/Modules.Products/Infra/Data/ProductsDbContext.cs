using Kripton.Erp.Modules.Products.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Kripton.Erp.Modules.Products.Infra.Data
{
    public class ProductsDbContext : DbContext
    {
        public ProductsDbContext(DbContextOptions<ProductsDbContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Brand> Brands { get; set; }
        public DbSet<ProductPriceHistory> ProductPriceHistories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Product>(b =>
            {
                b.ToTable("Products");
                b.HasKey(x => x.Id);
                b.Property(x => x.SKU).IsRequired().HasMaxLength(100);
                b.HasIndex(x => new { x.TenantId, x.SKU }).IsUnique();
                b.Property(x => x.Barcode).HasMaxLength(100);
                b.Property(x => x.Name).IsRequired().HasMaxLength(300);
                b.Property(x => x.UnitOfMeasure).HasMaxLength(20);
                b.Property(x => x.Cost).HasPrecision(18,2);
                b.Property(x => x.Price).HasPrecision(18,2);
                b.Property(x => x.MarginPercent).HasPrecision(5,2);
                b.Property(x => x.MinStock).HasPrecision(18,2);
                b.Property(x => x.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
                b.Property(x => x.LogoUrl).HasMaxLength(500);
            });

            modelBuilder.Entity<Category>(b =>
            {
                b.ToTable("Categories");
                b.HasKey(x => x.Id);
                b.Property(x => x.Name).IsRequired().HasMaxLength(200);
            });

            modelBuilder.Entity<Brand>(b =>
            {
                b.ToTable("Brands");
                b.HasKey(x => x.Id);
                b.Property(x => x.Name).IsRequired().HasMaxLength(200);
            });

            modelBuilder.Entity<ProductPriceHistory>(b =>
            {
                b.ToTable("ProductPriceHistory");
                b.HasKey(x => x.Id);
                b.Property(x => x.OldPrice).HasPrecision(18,2);
                b.Property(x => x.NewPrice).HasPrecision(18,2);
                b.Property(x => x.OldCost).HasPrecision(18,2);
                b.Property(x => x.NewCost).HasPrecision(18,2);
                b.HasIndex(x => x.ProductId);
            });
        }
    }
}

