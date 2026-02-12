using System;

namespace Kripton.Erp.Modules.Products.Application.DTOs
{
    public class ProductPriceHistoryDto
    {
        public Guid Id { get; set; }
        public Guid ProductId { get; set; }
        public decimal OldPrice { get; set; }
        public decimal NewPrice { get; set; }
        public decimal OldCost { get; set; }
        public decimal NewCost { get; set; }
        public Guid? ChangedByUserId { get; set; }
        public DateTime ChangedAt { get; set; }
        public string? Reason { get; set; }
    }
}

