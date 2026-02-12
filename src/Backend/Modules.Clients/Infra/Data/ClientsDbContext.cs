using Kripton.Erp.Modules.Clients.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Kripton.Erp.Modules.Clients.Infra.Data
{
    public class ClientsDbContext : DbContext
    {
        public ClientsDbContext(DbContextOptions<ClientsDbContext> options) : base(options) { }

        public DbSet<Client> Clients { get; set; }
        public DbSet<PurchaseHistory> PurchaseHistories { get; set; }
        public DbSet<Payment> Payments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Client>(b =>
            {
                b.ToTable("Clients");
                b.HasKey(x => x.Id);
                b.Property(x => x.Name).IsRequired().HasMaxLength(200);
                b.Property(x => x.CpfCnpj).IsRequired().HasMaxLength(20);
                b.HasIndex(x => x.CpfCnpj).IsUnique();
                b.Property(x => x.InscricaoEstadual).HasMaxLength(50);
                b.Property(x => x.State).HasMaxLength(50);
                b.Property(x => x.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
                b.HasQueryFilter(c => !c.IsDeleted);
            });

            modelBuilder.Entity<PurchaseHistory>(b =>
            {
                b.ToTable("PurchaseHistories");
                b.HasKey(x => x.Id);
                b.Property(x => x.Description).HasMaxLength(1000);
                b.HasIndex(x => x.ClientId);
            });

            modelBuilder.Entity<Payment>(b =>
            {
                b.ToTable("Payments");
                b.HasKey(x => x.Id);
                b.Property(x => x.Description).HasMaxLength(500);
                b.Property(x => x.PaidAt).HasDefaultValueSql("SYSUTCDATETIME()");
                b.HasIndex(x => x.ClientId);
            });
        }
    }
}

