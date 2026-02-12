using Kripton.Erp.Modules.Companies.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Kripton.Erp.Modules.Companies.Infra.Data
{
    public class CompaniesDbContext : DbContext
    {
        public CompaniesDbContext(DbContextOptions<CompaniesDbContext> options) : base(options) { }

        public DbSet<Company> Companies { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Company>(b =>
            {
                b.ToTable("Companies");
                b.HasKey(x => x.Id);
                b.Property(x => x.Name).IsRequired().HasMaxLength(200);
                b.Property(x => x.Cnpj).IsRequired().HasMaxLength(20);
                b.HasIndex(x => x.Cnpj).IsUnique();
                b.Property(x => x.LogoUrl).HasMaxLength(500);
                b.Property(x => x.PostalCode).HasMaxLength(20);
                b.Property(x => x.State).HasMaxLength(50);
                b.Property(x => x.City).HasMaxLength(100);
                b.Property(x => x.Neighborhood).HasMaxLength(100);
                b.Property(x => x.Street).HasMaxLength(200);
                b.Property(x => x.Number).HasMaxLength(20);
                b.Property(x => x.Complement).HasMaxLength(200);
                b.Property(x => x.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
            });
        }
    }
}

