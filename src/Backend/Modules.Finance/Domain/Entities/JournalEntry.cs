using System;

namespace Kripton.Erp.Modules.Finance.Domain.Entities
{
    public class JournalEntry
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string Description { get; set; }
        public Guid? SourceEntityId { get; set; } // e.g., AccountsReceivable.Id
        public Guid CompanyId { get; set; }
        public virtual System.Collections.Generic.List<JournalEntryLine> Lines { get; set; } = new System.Collections.Generic.List<JournalEntryLine>();
    }

    public class JournalEntryLine
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid JournalEntryId { get; set; }
        public string AccountCode { get; set; } // e.g., "1.1.1.01"
        public decimal Amount { get; set; }
        public bool IsDebit { get; set; }
    }
}

