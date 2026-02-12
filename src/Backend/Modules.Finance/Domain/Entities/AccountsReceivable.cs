using System;

namespace Kripton.Erp.Modules.Finance.Domain.Entities
{
    public enum AccountsReceivableStatus
    {
        Open = 0,
        PartiallyPaid = 1,
        Paid = 2,
        Overdue = 3
    }

    public class AccountsReceivable
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid OrderId { get; set; }
        public Guid CompanyId { get; set; }
        public Guid ClientId { get; set; }
        public DateTime DueDate { get; set; }
        public decimal Amount { get; set; }
        public decimal RemainingAmount { get; set; }
        public AccountsReceivableStatus Status { get; set; } = AccountsReceivableStatus.Open;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string? Description { get; set; }
    }
}

