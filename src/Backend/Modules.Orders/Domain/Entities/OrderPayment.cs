using System;

namespace Kripton.Erp.Modules.Orders.Domain.Entities
{
    public class OrderPayment
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid OrderId { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaidAt { get; set; } = DateTime.UtcNow;
        public string? Method { get; set; }

        public virtual Order Order { get; set; }
    }
}

