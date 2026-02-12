using System;

namespace Kripton.Erp.Modules.Inventory.Domain.Entities
{
    public enum StockMovementType
    {
        Entry = 1,
        Exit = 2,
        Adjustment = 3
    }

    public class StockMovement
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid ProductId { get; set; }
        public Guid CompanyId { get; set; }
        public StockMovementType Type { get; set; }
        public decimal Quantity { get; set; }
        public DateTime OccurredAt { get; set; } = DateTime.UtcNow;
        public string? Reference { get; set; } // e.g., OrderId, PurchaseId, Manual
        public Guid? UserId { get; set; }
        public string? Note { get; set; }
    }
}

