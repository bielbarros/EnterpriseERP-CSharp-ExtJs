using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Kripton.Erp.Modules.Clients.Application.DTOs;
using Kripton.Erp.Modules.Clients.Application.Services.Interfaces;
using Kripton.Erp.Modules.Clients.Domain.Repositories;
using Kripton.Erp.Modules.Clients.Domain.ValueObjects;
using Kripton.Erp.Modules.Clients.Domain.Entities;

namespace Kripton.Erp.Modules.Clients.Application.Services
{
    public class ClientService : IClientService
    {
        private readonly IClientRepository _repo;

        public ClientService(IClientRepository repo)
        {
            _repo = repo;
        }

        public async Task<ClientDto> CreateAsync(CreateClientDto dto)
        {
            var digits = new string(dto.CpfCnpj.Where(char.IsDigit).ToArray());
            if (dto.IsLegalPerson)
            {
                if (!Kripton.Erp.Modules.Companies.Domain.ValueObjects.Cnpj.IsValid(digits))
                    throw new ArgumentException("CNPJ inválido.");
            }
            else
            {
                if (!Cpf.IsValid(digits)) throw new ArgumentException("CPF inválido.");
            }

            var existing = await _repo.GetByCpfCnpjAsync(digits);
            if (existing != null) throw new Kripton.Erp.Common.Exceptions.BusinessException("Cliente já cadastrado.");

            var client = new Client
            {
                TenantId = dto.TenantId,
                Type = dto.IsLegalPerson ? PersonType.Legal : PersonType.Physical,
                Name = dto.Name,
                CpfCnpj = digits,
                InscricaoEstadual = dto.InscricaoEstadual,
                State = dto.State,
                CreditLimit = dto.CreditLimit,
                IsActive = true,
                IsDeleted = false
            };

            await _repo.AddAsync(client);
            await _repo.SaveChangesAsync();

            return new ClientDto
            {
                Id = client.Id,
                TenantId = client.TenantId,
                Name = client.Name,
                CpfCnpj = client.CpfCnpj,
                InscricaoEstadual = client.InscricaoEstadual,
                CreditLimit = client.CreditLimit,
                IsActive = client.IsActive
            };
        }

        public async Task<ClientDto> GetByIdAsync(Guid id)
        {
            var c = await _repo.GetByIdAsync(id);
            if (c == null || c.IsDeleted) return null;
            return new ClientDto
            {
                Id = c.Id,
                TenantId = c.TenantId,
                Name = c.Name,
                CpfCnpj = c.CpfCnpj,
                InscricaoEstadual = c.InscricaoEstadual,
                CreditLimit = c.CreditLimit,
                IsActive = c.IsActive
            };
        }

        public async Task<IEnumerable<ClientDto>> ListByTenantAsync(Guid tenantId)
        {
            var list = await _repo.ListByTenantAsync(tenantId);
            return list.Where(c => !c.IsDeleted).Select(c => new ClientDto
            {
                Id = c.Id,
                TenantId = c.TenantId,
                Name = c.Name,
                CpfCnpj = c.CpfCnpj,
                InscricaoEstadual = c.InscricaoEstadual,
                CreditLimit = c.CreditLimit,
                IsActive = c.IsActive
            });
        }

        public async Task UpdateAsync(Guid id, CreateClientDto dto)
        {
            var c = await _repo.GetByIdAsync(id);
            if (c == null) throw new Kripton.Erp.Common.Exceptions.BusinessException("Cliente não encontrado.");

            var digits = new string(dto.CpfCnpj.Where(char.IsDigit).ToArray());
            if (dto.IsLegalPerson)
            {
                if (!Kripton.Erp.Modules.Companies.Domain.ValueObjects.Cnpj.IsValid(digits))
                    throw new ArgumentException("CNPJ inválido.");
                // inscrição estadual obrigatória para pessoa jurídica
                if (string.IsNullOrWhiteSpace(dto.InscricaoEstadual))
                    throw new Kripton.Erp.Common.Exceptions.BusinessException("Inscrição Estadual obrigatória para pessoa jurídica.");
                // validar IE por estado
                if (!Domain.Validators.InscricaoEstadualValidator.IsValid(dto.InscricaoEstadual, dto.State))
                    throw new Kripton.Erp.Common.Exceptions.BusinessException("Inscrição Estadual inválida para o estado informado.");
            }
            else
            {
                if (!Cpf.IsValid(digits)) throw new ArgumentException("CPF inválido.");
            }

            c.Name = dto.Name;
            c.State = dto.State;
            c.CpfCnpj = digits;
            c.InscricaoEstadual = dto.InscricaoEstadual;
            c.CreditLimit = dto.CreditLimit;

            await _repo.UpdateAsync(c);
            await _repo.SaveChangesAsync();
        }

        public async Task SoftDeleteAsync(Guid id)
        {
            var c = await _repo.GetByIdAsync(id);
            if (c == null) throw new Kripton.Erp.Common.Exceptions.BusinessException("Cliente não encontrado.");
            c.IsDeleted = true;
            await _repo.SoftDeleteAsync(c);
            await _repo.SaveChangesAsync();
        }

        public async Task AddPurchaseAsync(Guid clientId, PurchaseDto dto)
        {
            var c = await _repo.GetByIdAsync(clientId);
            if (c == null || c.IsDeleted) throw new Kripton.Erp.Common.Exceptions.BusinessException("Cliente inválido.");
            // Verificar limite de crédito: soma de compras já realizadas - pagamentos + esta compra
            var history = await _repo.GetPurchaseHistoryAsync(clientId);
            var purchasesTotal = history.Sum(h => h.Amount);
            var paymentsTotal = await _repo.GetPaymentsSumAsync(clientId);
            if (purchasesTotal - paymentsTotal + dto.Amount > c.CreditLimit) throw new Kripton.Erp.Common.Exceptions.BusinessException("Limite de crédito excedido.");

            var purchase = new PurchaseHistory
            {
                ClientId = clientId,
                Amount = dto.Amount,
                Description = dto.Description
            };
            await _repo.AddPurchaseAsync(purchase);
            await _repo.SaveChangesAsync();
        }

        public async Task AddPaymentAsync(Guid clientId, PaymentDto dto)
        {
            var c = await _repo.GetByIdAsync(clientId);
            if (c == null || c.IsDeleted) throw new InvalidOperationException("Cliente inválido.");
            var payment = new Domain.Entities.Payment
            {
                ClientId = clientId,
                Amount = dto.Amount,
                Description = dto.Description
            };
            await _repo.AddPaymentAsync(payment);
            await _repo.SaveChangesAsync();
        }

        public async Task<IEnumerable<PurchaseDto>> GetPurchaseHistoryAsync(Guid clientId)
        {
            var hist = await _repo.GetPurchaseHistoryAsync(clientId);
            return hist.Select(h => new PurchaseDto { Amount = h.Amount, Description = h.Description });
        }

        public async Task<IEnumerable<PaymentDto>> GetPaymentsAsync(Guid clientId)
        {
            var payments = await _repo.GetPaymentsAsync(clientId);
            return payments.Select(p => new PaymentDto { Amount = p.Amount, Description = p.Description });
        }

        public async Task<CreditSummaryDto> GetCreditSummaryAsync(Guid clientId)
        {
            var c = await _repo.GetByIdAsync(clientId);
            if (c == null || c.IsDeleted) throw new Kripton.Erp.Common.Exceptions.BusinessException("Cliente inválido.");

            var purchases = await _repo.GetPurchaseHistoryAsync(clientId);
            var payments = await _repo.GetPaymentsAsync(clientId);

            var purchasesTotal = purchases.Sum(p => p.Amount);
            var paymentsTotal = payments.Sum(p => p.Amount);
            var currentBalance = purchasesTotal - paymentsTotal;
            var available = c.CreditLimit - currentBalance;

            return new CreditSummaryDto
            {
                ClientId = clientId,
                CreditLimit = c.CreditLimit,
                PurchasesTotal = purchasesTotal,
                PaymentsTotal = paymentsTotal,
                CurrentBalance = currentBalance,
                AvailableCredit = available < 0 ? 0 : available
            };
        }
    }
}

