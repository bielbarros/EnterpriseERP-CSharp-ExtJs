using System.Threading.Tasks;
using Kripton.Erp.Modules.Finance.Domain.Entities;
using Kripton.Erp.Modules.Finance.Domain.Repositories;
using Kripton.Erp.Modules.Finance.Infra.Data;

namespace Kripton.Erp.Modules.Finance.Infra.Repositories
{
    public class JournalRepository : IJournalRepository
    {
        private readonly FinanceDbContext _db;
        public JournalRepository(FinanceDbContext db) { _db = db; }
        public async Task AddJournalAsync(JournalEntry entry)
        {
            // Persist entry and its lines
            await _db.JournalEntries.AddAsync(entry);
            if (entry.Lines != null && entry.Lines.Count > 0)
            {
                foreach (var line in entry.Lines)
                {
                    await _db.JournalEntryLines.AddAsync(line);
                }
            }
        }
        public async Task SaveChangesAsync() => await _db.SaveChangesAsync();
    }
}

