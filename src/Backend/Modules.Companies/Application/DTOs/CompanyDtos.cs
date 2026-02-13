using System;

namespace Kripton.Erp.Modules.Companies.Application.DTOs
{
    public class CreateCompanyDto
    {
        public Guid TenantId { get; set; }
        public string Name { get; set; }
        public string Cnpj { get; set; }
        public string LogoUrl { get; set; }
        public string Street { get; set; }
        public string Number { get; set; }
        public string Complement { get; set; }
        public string Neighborhood { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string PostalCode { get; set; }
    }

    public class CompanyDto
    {
        public Guid Id { get; set; }
        public Guid TenantId { get; set; }
        public string Name { get; set; }
        public string Cnpj { get; set; }
        public string LogoUrl { get; set; }
        public bool IsActive { get; set; }
        public string Street { get; set; }
        public string Number { get; set; }
        public string Complement { get; set; }
        public string Neighborhood { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string PostalCode { get; set; }
    }
}

