using Kripton.Erp.Modules.Finance.Domain.Entities;
using System;
using System.Threading.Tasks;

namespace Kripton.Erp.Modules.Finance.Domain.Repositories
{
    public interface IJournalRepository
    {
        Task AddJournalAsync(JournalEntry entry);
        Task SaveChangesAsync();
    }
}

