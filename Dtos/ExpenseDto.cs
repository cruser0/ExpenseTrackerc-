using ExpenseTrackerC_.Entities;

namespace ExpenseTrackerC_.DTOs
{
    public class ExpenseDto
    {
        public int ExpenseId { get; set; }
        public string? Description { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public ExpenseType ExpenseType { get; set; }
        public RecurringExpenseType? RecurringExpenseType { get; set; }
        public ExpenseCategory ExpenseCategory { get; set; }
    }

    public class ExpenseForCreationDto
    {
        public string? Description { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
        public ExpenseType ExpenseType { get; set; } = ExpenseType.OneTime;
        public RecurringExpenseType? RecurringExpenseType { get; set; }
        public ExpenseCategory ExpenseCategory { get; set; } = ExpenseCategory.Other;
    }
}
