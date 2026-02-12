using System;
using System.Collections.Generic;

namespace Kripton.Erp.Modules.Clients.Application.DTOs
{
    public class CreateClientDto
    {
        public Guid TenantId { get; set; }
        public string Name { get; set; }
        public string CpfCnpj { get; set; }
        public string? InscricaoEstadual { get; set; }
        public string? State { get; set; }
        public decimal CreditLimit { get; set; }
        public bool IsLegalPerson { get; set; }
    }

    public class ClientDto
    {
        public Guid Id { get; set; }
        public Guid TenantId { get; set; }
        public string Name { get; set; }
        public string CpfCnpj { get; set; }
        public string? InscricaoEstadual { get; set; }
        public string? State { get; set; }
        public decimal CreditLimit { get; set; }
        public bool IsActive { get; set; }
    }

    public class PurchaseDto
    {
        public decimal Amount { get; set; }
        public string Description { get; set; }
    }
}

