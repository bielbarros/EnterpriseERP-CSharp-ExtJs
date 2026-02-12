using System;
using System.Collections.Generic;

namespace Kripton.Erp.Modules.Orders.Domain.Entities
{
    public enum OrderStatus
    {
        Draft = 0,
        Confirmed = 1,
        Invoiced = 2,
        Cancelled = 3
    }

    public class Order
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid TenantId { get; set; }
        public Guid CompanyId { get; set; }
        public Guid ClientId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public OrderStatus Status { get; set; } = OrderStatus.Draft;
        public decimal TotalAmount { get; set; }
        public decimal TotalTaxes { get; set; }
        public decimal TotalDiscounts { get; set; }
        public virtual List<OrderItem> Items { get; set; } = new List<OrderItem>();
        public virtual List<OrderPayment> Payments { get; set; } = new List<OrderPayment>();
    }
}

