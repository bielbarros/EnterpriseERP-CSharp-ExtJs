using Kripton.Erp.Modules.Finance.Application.DTOs;
using System;
using System.Threading.Tasks;

namespace Kripton.Erp.Modules.Finance.Application.Services.Interfaces
{
    public interface IAccountsReceivableService
    {
        Task CreateForOrderAsync(CreateAccountsReceivableDto dto);
        Task<CreditEntryDto?> GetByOrderAsync(Guid orderId);
        Task<IEnumerable<CreditEntryDto>> ListByCompanyAsync(Guid companyId);
        Task<CreditEntryDto?> GetByIdAsync(Guid id);
        Task ApplyPaymentAsync(Guid id, decimal amount, DateTime paymentDate);
    }
}

