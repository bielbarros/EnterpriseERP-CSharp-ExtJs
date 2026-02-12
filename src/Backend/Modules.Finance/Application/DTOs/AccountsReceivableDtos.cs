using System;

namespace Kripton.Erp.Modules.Finance.Application.DTOs
{
    public class CreateAccountsReceivableDto
    {
        public Guid OrderId { get; set; }
        public Guid CompanyId { get; set; }
        public Guid ClientId { get; set; }
        public DateTime DueDate { get; set; }
        public decimal Amount { get; set; }
        public string? Description { get; set; }
    }

    public class CreditEntryDto
    {
        public Guid Id { get; set; }
        public Guid OrderId { get; set; }
        public decimal Amount { get; set; }
        public decimal RemainingAmount { get; set; }
        public string Status { get; set; }
    }
}

