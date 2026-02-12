using System;

namespace Kripton.Erp.Modules.Clients.Application.DTOs
{
    public class CreditSummaryDto
    {
        public Guid ClientId { get; set; }
        public decimal CreditLimit { get; set; }
        public decimal PurchasesTotal { get; set; }
        public decimal PaymentsTotal { get; set; }
        public decimal CurrentBalance { get; set; } // purchases - payments
        public decimal AvailableCredit { get; set; } // creditLimit - CurrentBalance
    }
}

