using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Kripton.Erp.Modules.Companies.Application.DTOs;
using Kripton.Erp.Modules.Companies.Application.Services.Interfaces;
using Kripton.Erp.Modules.Companies.Domain.Repositories;
using Kripton.Erp.Modules.Companies.Domain.ValueObjects;

namespace Kripton.Erp.Modules.Companies.Application.Services
{
    public class CompanyService : ICompanyService
    {
        private readonly ICompanyRepository _repo;

        public CompanyService(ICompanyRepository repo)
        {
            _repo = repo;
        }

        public async Task<CompanyDto> CreateAsync(CreateCompanyDto dto)
        {
            if (!Cnpj.IsValid(dto.Cnpj)) throw new ArgumentException("CNPJ inválido.");

            var existing = await _repo.GetByCnpjAsync(dto.Cnpj);
            if (existing != null) throw new InvalidOperationException("Empresa com este CNPJ já existe.");

            var company = new Domain.Entities.Company
            {
                TenantId = dto.TenantId,
                Name = dto.Name,
                Cnpj = dto.Cnpj,
                LogoUrl = dto.LogoUrl,
                Street = dto.Street,
                Number = dto.Number,
                Complement = dto.Complement,
                Neighborhood = dto.Neighborhood,
                City = dto.City,
                State = dto.State,
                PostalCode = dto.PostalCode,
                IsActive = true
            };

            await _repo.AddAsync(company);
            await _repo.SaveChangesAsync();

            return new CompanyDto
            {
                Id = company.Id,
                TenantId = company.TenantId,
                Name = company.Name,
                Cnpj = company.Cnpj,
                LogoUrl = company.LogoUrl,
                IsActive = company.IsActive
            };
        }

        public async Task<CompanyDto> GetByIdAsync(Guid id)
        {
            var c = await _repo.GetByIdAsync(id);
            if (c == null) return null;
            return new CompanyDto
            {
                Id = c.Id,
                TenantId = c.TenantId,
                Name = c.Name,
                Cnpj = c.Cnpj,
                LogoUrl = c.LogoUrl,
                IsActive = c.IsActive
            };
        }

        public async Task<IEnumerable<CompanyDto>> ListByTenantAsync(Guid tenantId)
        {
            var list = await _repo.ListAsync(tenantId);
            return list.Select(c => new CompanyDto
            {
                Id = c.Id,
                TenantId = c.TenantId,
                Name = c.Name,
                Cnpj = c.Cnpj,
                LogoUrl = c.LogoUrl,
                IsActive = c.IsActive
            });
        }

        public async Task UpdateAsync(Guid id, CreateCompanyDto dto)
        {
            var c = await _repo.GetByIdAsync(id);
            if (c == null) throw new InvalidOperationException("Empresa não encontrada.");

            if (!Cnpj.IsValid(dto.Cnpj)) throw new ArgumentException("CNPJ inválido.");

            c.Name = dto.Name;
            c.Cnpj = dto.Cnpj;
            c.LogoUrl = dto.LogoUrl;
            c.Street = dto.Street;
            c.Number = dto.Number;
            c.Complement = dto.Complement;
            c.Neighborhood = dto.Neighborhood;
            c.City = dto.City;
            c.State = dto.State;
            c.PostalCode = dto.PostalCode;

            await _repo.UpdateAsync(c);
            await _repo.SaveChangesAsync();
        }

        public async Task SetStatusAsync(Guid id, bool isActive)
        {
            var c = await _repo.GetByIdAsync(id);
            if (c == null) throw new InvalidOperationException("Empresa não encontrada.");
            c.IsActive = isActive;
            await _repo.UpdateAsync(c);
            await _repo.SaveChangesAsync();
        }
    }
}

