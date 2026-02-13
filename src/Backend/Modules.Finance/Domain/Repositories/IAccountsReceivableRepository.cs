using Kripton.Erp.Modules.Finance.Domain.Entities;
using System;
using System.Threading.Tasks;

namespace Kripton.Erp.Modules.Finance.Domain.Repositories
{
    public interface IAccountsReceivableRepository
    {
        Task AddAsync(AccountsReceivable ar);
        Task<AccountsReceivable?> GetByOrderIdAsync(Guid orderId);
        Task<IEnumerable<AccountsReceivable>> ListByCompanyAsync(Guid companyId);
        Task<AccountsReceivable?> GetByIdAsync(Guid id);
        Task UpdateAsync(AccountsReceivable ar);
        Task SaveChangesAsync();
    }
}

