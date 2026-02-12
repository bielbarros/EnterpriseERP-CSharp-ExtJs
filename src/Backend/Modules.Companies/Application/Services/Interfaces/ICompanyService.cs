using Kripton.Erp.Modules.Companies.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Kripton.Erp.Modules.Companies.Application.Services.Interfaces
{
    public interface ICompanyService
    {
        Task<CompanyDto> CreateAsync(CreateCompanyDto dto);
        Task<CompanyDto> GetByIdAsync(Guid id);
        Task<IEnumerable<CompanyDto>> ListByTenantAsync(Guid tenantId);
        Task UpdateAsync(Guid id, CreateCompanyDto dto);
        Task SetStatusAsync(Guid id, bool isActive);
    }
}

