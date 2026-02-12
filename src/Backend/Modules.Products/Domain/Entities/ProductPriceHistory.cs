using System;

namespace Kripton.Erp.Modules.Products.Domain.Entities
{
    public class ProductPriceHistory
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid ProductId { get; set; }
        public decimal OldPrice { get; set; }
        public decimal NewPrice { get; set; }
        public decimal OldCost { get; set; }
        public decimal NewCost { get; set; }
        public Guid? ChangedByUserId { get; set; }
        public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
        public string? Reason { get; set; }
    }
}

