using System;
using System.Threading.Tasks;
using Kripton.Erp.Modules.Finance.Application.Services.Interfaces;
using Kripton.Erp.Modules.Finance.Application.DTOs;
using Kripton.Erp.Modules.Finance.Domain.Entities;
using Kripton.Erp.Modules.Finance.Domain.Repositories;

namespace Kripton.Erp.Modules.Finance.Application.Services
{
    public class AccountsReceivableService : IAccountsReceivableService
    {
        private readonly IAccountsReceivableRepository _repo;

        public AccountsReceivableService(IAccountsReceivableRepository repo)
        {
            _repo = repo;
        }

        public async Task CreateForOrderAsync(CreateAccountsReceivableDto dto)
        {
            var existing = await _repo.GetByOrderIdAsync(dto.OrderId);
            if (existing != null) throw new Kripton.Erp.Common.Exceptions.BusinessException("Conta a receber já criada para este pedido.");

            var ar = new AccountsReceivable
            {
                OrderId = dto.OrderId,
                CompanyId = dto.CompanyId,
                ClientId = dto.ClientId,
                DueDate = dto.DueDate,
                Amount = dto.Amount,
                RemainingAmount = dto.Amount,
                Description = dto.Description
            };

            await _repo.AddAsync(ar);
            await _repo.SaveChangesAsync();
        }

        public async Task<CreditEntryDto?> GetByOrderAsync(Guid orderId)
        {
            var a = await _repo.GetByOrderIdAsync(orderId);
            if (a == null) return null;
            return new CreditEntryDto
            {
                Id = a.Id,
                OrderId = a.OrderId,
                Amount = a.Amount,
                RemainingAmount = a.RemainingAmount,
                Status = a.Status.ToString()
            };
        }
    }
}

