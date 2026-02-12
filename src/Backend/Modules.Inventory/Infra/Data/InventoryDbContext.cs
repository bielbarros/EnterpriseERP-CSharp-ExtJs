using Kripton.Erp.Modules.Inventory.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Kripton.Erp.Modules.Inventory.Infra.Data
{
    public class InventoryDbContext : DbContext
    {
        public InventoryDbContext(DbContextOptions<InventoryDbContext> options) : base(options) { }

        public DbSet<StockMovement> StockMovements { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<StockMovement>(b =>
            {
                b.ToTable("StockMovements");
                b.HasKey(x => x.Id);
                b.Property(x => x.Quantity).HasPrecision(18,2);
                b.Property(x => x.OccurredAt).HasDefaultValueSql("SYSUTCDATETIME()");
                b.HasIndex(x => new { x.ProductId, x.CompanyId });
            });
        }
    }
}

