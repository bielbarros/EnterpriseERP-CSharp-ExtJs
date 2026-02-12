using Kripton.Erp.Modules.Finance.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Kripton.Erp.Modules.Finance.Infra.Data
{
    public class FinanceDbContext : DbContext
    {
        public FinanceDbContext(DbContextOptions<FinanceDbContext> options) : base(options) { }

        public DbSet<AccountsReceivable> AccountsReceivables { get; set; }
        public DbSet<Domain.Entities.JournalEntry> JournalEntries { get; set; }
        public DbSet<Domain.Entities.JournalEntryLine> JournalEntryLines { get; set; }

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
            modelBuilder.Entity<Domain.Entities.JournalEntry>(b =>
            {
                b.ToTable("JournalEntries");
                b.HasKey(x => x.Id);
                b.Property(x => x.Description).HasMaxLength(1000);
                b.Property(x => x.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
            });
            modelBuilder.Entity<Domain.Entities.JournalEntryLine>(b =>
            {
                b.ToTable("JournalEntryLines");
                b.HasKey(x => x.Id);
                b.Property(x => x.AccountCode).HasMaxLength(50);
                b.Property(x => x.Amount).HasPrecision(18,2);
            });
        }
    }
}

