using System;

namespace Kripton.Erp.Modules.Inventory.Application.DTOs
{
    public class CreateStockMovementDto
    {
        public Guid ProductId { get; set; }
        public Guid CompanyId { get; set; }
        public string Type { get; set; } // Entry/Exit/Adjustment
        public decimal Quantity { get; set; }
        public string? Reference { get; set; }
        public Guid? UserId { get; set; }
        public string? Note { get; set; }
    }

    public class StockMovementDto
    {
        public Guid Id { get; set; }
        public Guid ProductId { get; set; }
        public Guid CompanyId { get; set; }
        public string Type { get; set; }
        public decimal Quantity { get; set; }
        public DateTime OccurredAt { get; set; }
        public string? Reference { get; set; }
        public Guid? UserId { get; set; }
        public string? Note { get; set; }
    }
}

