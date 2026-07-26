using ExpenseTrackerC_.Enums;

namespace ExpenseTrackerC_.Entities
{
    public class Expense
    {
        public int ExpenseId { get; set; }

        public required string Title { get; set; }
        public string? Description { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; } = DateTime.UtcNow;

        public int CategoryId { get; set; }
        public virtual Category Category { get; set; } = null!;

        public Guid PayerId { get; set; }
        public virtual User Payer { get; set; } = null!;

        public ContextType ContextType { get; set; } = ContextType.Personal;

        /// <summary>Null when ContextType is Personal; required when Family.</summary>
        public int? FamilyId { get; set; }
        public virtual Family? Family { get; set; }

        public SplitMethod SplitMethod { get; set; } = SplitMethod.Personal;

        /// <summary>Set when this expense was auto-generated from a recurring template.</summary>
        public int? RecurringExpenseTemplateId { get; set; }
        public virtual RecurringExpenseTemplate? RecurringExpenseTemplate { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public virtual ICollection<ExpenseParticipant> Participants { get; set; } = new List<ExpenseParticipant>();
    }
}
