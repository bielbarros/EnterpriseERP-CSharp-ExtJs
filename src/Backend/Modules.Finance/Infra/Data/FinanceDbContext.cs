using Kripton.Erp.Modules.Finance.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Kripton.Erp.Modules.Finance.Infra.Data
{
    public class FinanceDbContext : DbContext
    {
        public FinanceDbContext(DbContextOptions<FinanceDbContext> options) : base(options) { }

        public DbSet<AccountsReceivable> AccountsReceivables { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<AccountsReceivable>(b =>
            {
                b.ToTable("AccountsReceivable");
                b.HasKey(x => x.Id);
                b.Property(x => x.Amount).HasPrecision(18,2);
                b.Property(x => x.RemainingAmount).HasPrecision(18,2);
                b.Property(x => x.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
                b.HasIndex(x => x.OrderId).IsUnique();
            });
        }
    }
}

