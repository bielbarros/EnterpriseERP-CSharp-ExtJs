using Kripton.Erp.Modules.Orders.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Kripton.Erp.Modules.Orders.Infra.Data
{
    public class OrdersDbContext : DbContext
    {
        public OrdersDbContext(DbContextOptions<OrdersDbContext> options) : base(options) { }

        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<OrderPayment> OrderPayments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Order>(b =>
            {
                b.ToTable("Orders");
                b.HasKey(x => x.Id);
                b.Property(x => x.TotalAmount).HasPrecision(18,2);
                b.Property(x => x.TotalTaxes).HasPrecision(18,2);
                b.Property(x => x.TotalDiscounts).HasPrecision(18,2);
                b.Property(x => x.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
            });

            modelBuilder.Entity<OrderItem>(b =>
            {
                b.ToTable("OrderItems");
                b.HasKey(x => x.Id);
                b.Property(x => x.Quantity).HasPrecision(18,2);
                b.Property(x => x.UnitPrice).HasPrecision(18,2);
                b.Property(x => x.Discount).HasPrecision(18,2);
                b.Property(x => x.Taxes).HasPrecision(18,2);
                b.Property(x => x.LineTotal).HasPrecision(18,2);
                b.HasIndex(x => x.OrderId);
            });

            modelBuilder.Entity<OrderPayment>(b =>
            {
                b.ToTable("OrderPayments");
                b.HasKey(x => x.Id);
                b.Property(x => x.Amount).HasPrecision(18,2);
                b.HasIndex(x => x.OrderId);
            });
        }
    }
}

