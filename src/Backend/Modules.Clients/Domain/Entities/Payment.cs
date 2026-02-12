using System;

namespace Kripton.Erp.Modules.Clients.Domain.Entities
{
    public class Payment
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid ClientId { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaidAt { get; set; } = DateTime.UtcNow;
        public string? Description { get; set; }

        public virtual Client Client { get; set; }
    }
}

