using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Kripton.Erp.Modules.Companies.Domain.Entities;
using Kripton.Erp.Modules.Companies.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Kripton.Erp.Modules.Companies.Infra.Data;

namespace Kripton.Erp.Modules.Companies.Infra.Repositories
{
    public class CompanyRepository : ICompanyRepository
    {
        private readonly CompaniesDbContext _db;

        public CompanyRepository(CompaniesDbContext db)
        {
            _db = db;
        }

        public async Task AddAsync(Company company)
        {
            await _db.Companies.AddAsync(company);
        }

        public async Task<Company> GetByCnpjAsync(string cnpj)
        {
            var digits = new string(cnpj.Where(char.IsDigit).ToArray());
            return await _db.Companies.FirstOrDefaultAsync(c => c.Cnpj == digits);
        }

        public async Task<Company> GetByIdAsync(Guid id)
        {
            return await _db.Companies.FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<IEnumerable<Company>> ListAsync(Guid tenantId)
        {
            return await _db.Companies.Where(c => c.TenantId == tenantId).ToListAsync();
        }

        public async Task UpdateAsync(Company company)
        {
            _db.Companies.Update(company);
            await Task.CompletedTask;
        }

        public async Task SaveChangesAsync()
        {
            await _db.SaveChangesAsync();
        }
    }
}

