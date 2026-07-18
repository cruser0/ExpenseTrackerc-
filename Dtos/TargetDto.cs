namespace ExpenseTrackerC_.DTOs
{
    public class TargetDto
    {
        public int TargetId { get; set; }
        public string Description { get; set; } = string.Empty;
        public decimal TargetAmount { get; set; }
        public decimal AmountInvested { get; set; }
        public int? DayOfMonth { get; set; }
        public DateTime? TargetDate { get; set; }
    }

    public class TargetForCreationDto
    {
        public string Description { get; set; } = string.Empty;
        public decimal TargetAmount { get; set; }
        public decimal AmountInvested { get; set; }
        public int? DayOfMonth { get; set; }
        public DateTime? TargetDate { get; set; }
    }
}
