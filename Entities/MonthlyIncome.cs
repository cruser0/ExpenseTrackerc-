namespace ExpenseTrackerC_.Entities
{
    /// <summary>
    /// A user's income for one specific calendar month/year - never a single
    /// global value, since income can vary month to month.
    /// </summary>
    public class MonthlyIncome
    {
        public int MonthlyIncomeId { get; set; }

        public Guid UserId { get; set; }
        public virtual User User { get; set; } = null!;

        public int Year { get; set; }
        public int Month { get; set; } // 1-12

        public decimal Amount { get; set; }

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
