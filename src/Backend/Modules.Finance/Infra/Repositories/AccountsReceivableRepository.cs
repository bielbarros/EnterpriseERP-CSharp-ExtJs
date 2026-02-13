using System;
using System.Threading.Tasks;
using Kripton.Erp.Modules.Finance.Domain.Entities;
using Kripton.Erp.Modules.Finance.Domain.Repositories;
using Kripton.Erp.Modules.Finance.Infra.Data;
using Microsoft.EntityFrameworkCore;

namespace Kripton.Erp.Modules.Finance.Infra.Repositories
{
    public class AccountsReceivableRepository : IAccountsReceivableRepository
    {
        private readonly FinanceDbContext _db;

        public AccountsReceivableRepository(FinanceDbContext db)
        {
            _db = db;
        }

        public async Task AddAsync(AccountsReceivable ar)
        {
            await _db.AccountsReceivables.AddAsync(ar);
        }

        public async Task<AccountsReceivable?> GetByOrderIdAsync(Guid orderId)
        {
            return await _db.AccountsReceivables.FirstOrDefaultAsync(a => a.OrderId == orderId);
        }

        public async Task SaveChangesAsync()
        {
            await _db.SaveChangesAsync();
        }

        public async Task<IEnumerable<AccountsReceivable>> ListByCompanyAsync(Guid companyId)
        {
            return await _db.AccountsReceivables.AsNoTracking().Where(a => a.CompanyId == companyId).ToListAsync();
        }

        public async Task<AccountsReceivable?> GetByIdAsync(Guid id)
        {
            return await _db.AccountsReceivables.FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task UpdateAsync(AccountsReceivable ar)
        {
            _db.AccountsReceivables.Update(ar);
        }
    }
}

