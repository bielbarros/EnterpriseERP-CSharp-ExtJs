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
        private readonly IJournalRepository _journalRepo;

        public AccountsReceivableService(IAccountsReceivableRepository repo, IJournalRepository journalRepo)
        {
            _repo = repo;
            _journalRepo = journalRepo;
        }

        public async Task CreateForOrderAsync(CreateAccountsReceivableDto dto)
        {
            var existing = await _repo.GetByOrderIdAsync(dto.OrderId);
            if (existing != null) throw new Kripton.Erp.Common.Exceptions.BusinessException("Conta a receber já criada para este pedido.");
            // Support installments: create one AR per installment
            var installments = Math.Max(1, dto.Installments);
            var baseAmount = Math.Floor((dto.Amount / installments) * 100m) / 100m;
            var remainder = dto.Amount - (baseAmount * installments);

            for (int i = 0; i < installments; i++)
            {
                var amount = baseAmount + (i == 0 ? remainder : 0m);
                var ar = new AccountsReceivable
                {
                    OrderId = dto.OrderId,
                    CompanyId = dto.CompanyId,
                    ClientId = dto.ClientId,
                    DueDate = dto.DueDate.AddDays(i * dto.DaysBetweenInstallments),
                    Amount = amount,
                    RemainingAmount = amount,
                    Description = dto.Description != null ? $"{dto.Description} (Parcela {i+1}/{installments})" : $"Parcela {i+1}/{installments}"
                };
                await _repo.AddAsync(ar);
                // create basic journal entry for the AR (Debit AR, Credit Sales)
                var journal = new Kripton.Erp.Modules.Finance.Domain.Entities.JournalEntry
                {
                    CompanyId = ar.CompanyId,
                    Description = $"AR for Order {ar.OrderId} - Parcela {i+1}/{installments}",
                    SourceEntityId = ar.Id
                };
                journal.Lines.Add(new Kripton.Erp.Modules.Finance.Domain.Entities.JournalEntryLine
                {
                    AccountCode = "1.1.1.01", // Accounts Receivable
                    Amount = amount,
                    IsDebit = true
                });
                journal.Lines.Add(new Kripton.Erp.Modules.Finance.Domain.Entities.JournalEntryLine
                {
                    AccountCode = "3.1.1.01", // Sales Revenue
                    Amount = amount,
                    IsDebit = false
                });
                // persist journal via repository if available (resolve via DI later)
                await _journalRepo.AddJournalAsync(journal);
            }
            await _repo.SaveChangesAsync();
            await _journalRepo.SaveChangesAsync();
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

        public async Task<IEnumerable<CreditEntryDto>> ListByCompanyAsync(Guid companyId)
        {
            var list = await _repo.ListByCompanyAsync(companyId);
            var res = new System.Collections.Generic.List<CreditEntryDto>();
            foreach (var a in list)
            {
                res.Add(new CreditEntryDto
                {
                    Id = a.Id,
                    OrderId = a.OrderId,
                    Amount = a.Amount,
                    RemainingAmount = a.RemainingAmount,
                    Status = a.Status.ToString()
                });
            }
            return res;
        }

        public async Task<CreditEntryDto?> GetByIdAsync(Guid id)
        {
            var a = await _repo.GetByIdAsync(id);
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

        public async Task ApplyPaymentAsync(Guid id, decimal amount, DateTime paymentDate)
        {
            var a = await _repo.GetByIdAsync(id);
            if (a == null) throw new Kripton.Erp.Common.Exceptions.BusinessException("Conta a receber não encontrada.");
            if (amount <= 0) throw new Kripton.Erp.Common.Exceptions.BusinessException("Valor de pagamento inválido.");
            if (a.RemainingAmount <= 0) throw new Kripton.Erp.Common.Exceptions.BusinessException("Conta já liquidada.");

            a.RemainingAmount -= amount;
            if (a.RemainingAmount <= 0) a.Status = AccountsReceivableStatus.Paid;

            // create a journal entry for payment (Debit Cash, Credit AR)
            var journal = new Kripton.Erp.Modules.Finance.Domain.Entities.JournalEntry
            {
                CompanyId = a.CompanyId,
                Description = $"Payment for AR {a.Id} on {paymentDate:yyyy-MM-dd}",
                SourceEntityId = a.Id
            };
            journal.Lines.Add(new Kripton.Erp.Modules.Finance.Domain.Entities.JournalEntryLine
            {
                AccountCode = "1.1.2.01", // Cash
                Amount = amount,
                IsDebit = true
            });
            journal.Lines.Add(new Kripton.Erp.Modules.Finance.Domain.Entities.JournalEntryLine
            {
                AccountCode = "1.1.1.01", // Accounts Receivable
                Amount = amount,
                IsDebit = false
            });

            await _repo.UpdateAsync(a);
            await _repo.SaveChangesAsync();
            await _journalRepo.AddJournalAsync(journal);
            await _journalRepo.SaveChangesAsync();
        }
    }
}

