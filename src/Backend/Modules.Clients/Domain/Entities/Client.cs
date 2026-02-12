using System;
using System.Collections.Generic;

namespace Kripton.Erp.Modules.Clients.Domain.Entities
{
    public enum PersonType
    {
        Physical,
        Legal
    }

    public class Client
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid TenantId { get; set; }
        public PersonType Type { get; set; }
        public string Name { get; set; }
        public string CpfCnpj { get; set; } // CPF or CNPJ digits only
        public string? InscricaoEstadual { get; set; }
        public string? State { get; set; }
        public decimal CreditLimit { get; set; } = 0m;
        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public virtual List<PurchaseHistory> PurchaseHistories { get; set; } = new List<PurchaseHistory>();
    }
}

