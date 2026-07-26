using ExpenseTrackerC_.Enums;

namespace ExpenseTrackerC_.DTOs
{
    public class RecurringExpenseTemplateDto
    {
        public int RecurringExpenseTemplateId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Amount { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public ContextType ContextType { get; set; }
        public int? FamilyId { get; set; }
        public RecurrenceFrequency Frequency { get; set; }
        public int DayOfMonth { get; set; }
        public bool IsActive { get; set; }
    }

    /// <summary>ContextType/FamilyId resolved server-side from the active context header, same as ExpenseForCreationDto.</summary>
    public class RecurringExpenseTemplateForCreationDto
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Amount { get; set; }
        public int CategoryId { get; set; }
        public RecurrenceFrequency Frequency { get; set; } = RecurrenceFrequency.Monthly;
        public int DayOfMonth { get; set; }
    }

    public class RecurringExpenseTemplateForUpdateDto
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Amount { get; set; }
        public int CategoryId { get; set; }
        public int DayOfMonth { get; set; }
        public bool IsActive { get; set; }
    }
}
