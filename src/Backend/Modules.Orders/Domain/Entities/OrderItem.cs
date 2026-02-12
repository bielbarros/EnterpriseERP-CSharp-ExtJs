using System;

namespace Kripton.Erp.Modules.Orders.Domain.Entities
{
    public class OrderItem
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid OrderId { get; set; }
        public Guid ProductId { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Discount { get; set; }
        public decimal Taxes { get; set; }
        public decimal LineTotal { get; set; } // (UnitPrice * Quantity) - Discount + Taxes

        public virtual Order Order { get; set; }
    }
}

