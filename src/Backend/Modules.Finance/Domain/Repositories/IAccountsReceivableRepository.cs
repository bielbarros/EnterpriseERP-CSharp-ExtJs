using Kripton.Erp.Modules.Finance.Domain.Entities;
using System;
using System.Threading.Tasks;

namespace Kripton.Erp.Modules.Finance.Domain.Repositories
{
    public interface IAccountsReceivableRepository
    {
        Task AddAsync(AccountsReceivable ar);
        Task<AccountsReceivable?> GetByOrderIdAsync(Guid orderId);
        Task SaveChangesAsync();
    }
}

