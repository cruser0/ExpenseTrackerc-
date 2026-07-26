using ExpenseTrackerC_.Enums;

namespace ExpenseTrackerC_.Entities
{
    /// <summary>
    /// Blueprint read by the background generation job. Recurring expenses
    /// always belong to the creator - every generated Expense's PayerId is
    /// CreatedByUserId, regardless of context.
    /// </summary>
    public class RecurringExpenseTemplate
    {
        public int RecurringExpenseTemplateId { get; set; }

        public required string Title { get; set; }
        public string? Description { get; set; }
        public decimal Amount { get; set; }

        public int CategoryId { get; set; }
        public virtual Category Category { get; set; } = null!;

        public Guid CreatedByUserId { get; set; }
        public virtual User CreatedByUser { get; set; } = null!;

        public ContextType ContextType { get; set; } = ContextType.Personal;
        public int? FamilyId { get; set; }
        public virtual Family? Family { get; set; }

        public RecurrenceFrequency Frequency { get; set; } = RecurrenceFrequency.Monthly;

        /// <summary>Day of month (1-31) the expense should be generated on. Clamped to the last day for shorter months.</summary>
        public int DayOfMonth { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public virtual ICollection<Expense> GeneratedExpenses { get; set; } = new List<Expense>();
    }
}
