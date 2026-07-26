namespace ExpenseTrackerC_.DTOs
{
    public class MonthlyIncomeDto
    {
        public int MonthlyIncomeId { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public decimal Amount { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class MonthlyIncomeForUpsertDto
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public decimal Amount { get; set; }
    }
}
