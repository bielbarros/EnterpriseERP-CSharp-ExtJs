using Kripton.Erp.Modules.Companies.Domain.Entities;
using System;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Kripton.Erp.Modules.Companies.Domain.Repositories
{
    public interface ICompanyRepository
    {
        Task AddAsync(Company company);
        Task<Company> GetByIdAsync(Guid id);
        Task<Company> GetByCnpjAsync(string cnpj);
        Task UpdateAsync(Company company);
        Task<IEnumerable<Company>> ListAsync(Guid tenantId);
        Task SaveChangesAsync();
    }
}

