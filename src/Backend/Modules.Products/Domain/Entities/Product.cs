using System;

namespace Kripton.Erp.Modules.Products.Domain.Entities
{
    public class Product
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid TenantId { get; set; }
        public string SKU { get; set; }
        public string Barcode { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }

        public Guid? CategoryId { get; set; }
        public Guid? BrandId { get; set; }
        public string UnitOfMeasure { get; set; } = "UN";

        public decimal Cost { get; set; }
        public decimal Price { get; set; }
        public decimal MarginPercent { get; set; } // stored as 0-100

        public decimal MinStock { get; set; } = 0m;
        public bool ControlsStock { get; set; } = true;
        public bool IsActive { get; set; } = true;
        public string? LogoUrl { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        public virtual Category? Category { get; set; }
        public virtual Brand? Brand { get; set; }
    }
}

