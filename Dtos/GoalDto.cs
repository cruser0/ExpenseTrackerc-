using ExpenseTrackerC_.Enums;

namespace ExpenseTrackerC_.DTOs
{
    public class GoalDto
    {
        public int GoalId { get; set; }
        public string Title { get; set; } = string.Empty;
        public decimal TargetAmount { get; set; }
        public decimal CurrentAmount { get; set; }
        public DateTime TargetDate { get; set; }
        public ContextType ContextType { get; set; }
        public int? FamilyId { get; set; }

        // Computed, not stored - filled in by the service layer.
        public decimal AmountRemaining => TargetAmount - CurrentAmount;
        public decimal ProgressPercentage => TargetAmount == 0 ? 0 : Math.Round(CurrentAmount / TargetAmount * 100, 1);
        public decimal? RequiredMonthlySaving { get; set; }
        public bool IsOnTrack { get; set; }
    }

    public class GoalForCreationDto
    {
        public string Title { get; set; } = string.Empty;
        public decimal TargetAmount { get; set; }
        public decimal CurrentAmount { get; set; } = 0;
        public DateTime TargetDate { get; set; }
    }

    public class GoalForUpdateDto
    {
        public string Title { get; set; } = string.Empty;
        public decimal TargetAmount { get; set; }
        public decimal CurrentAmount { get; set; }
        public DateTime TargetDate { get; set; }
    }
}
