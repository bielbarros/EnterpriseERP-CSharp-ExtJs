using System;

namespace Kripton.Erp.Modules.Products.Application.DTOs
{
    public class ProductDto
    {
        public Guid Id { get; set; }
        public Guid TenantId { get; set; }
        public string SKU { get; set; }
        public string Barcode { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public Guid? CategoryId { get; set; }
        public Guid? BrandId { get; set; }
        public string UnitOfMeasure { get; set; }
        public decimal Cost { get; set; }
        public decimal Price { get; set; }
        public decimal MarginPercent { get; set; }
        public decimal MinStock { get; set; }
        public bool ControlsStock { get; set; }
        public bool IsActive { get; set; }
        public string? LogoUrl { get; set; }
    }

    public class CreateProductDto
    {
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
        public decimal? MarginPercent { get; set; }
        public decimal MinStock { get; set; } = 0m;
        public bool ControlsStock { get; set; } = true;
        public string? LogoUrl { get; set; }
    }

    public class UpdateProductDto : CreateProductDto
    {
    }

    public class ChangePriceDto
    {
        public decimal NewPrice { get; set; }
        public decimal? NewCost { get; set; }
        public Guid? ChangedByUserId { get; set; }
        public string? Reason { get; set; }
    }
}

