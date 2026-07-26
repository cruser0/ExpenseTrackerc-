using ExpenseTrackerC_.Enums;

namespace ExpenseTrackerC_.Entities
{
    public class Goal
    {
        public int GoalId { get; set; }

        public required string Title { get; set; }
        public decimal TargetAmount { get; set; }
        public decimal CurrentAmount { get; set; } = 0;
        public DateTime TargetDate { get; set; }

        public Guid OwnerUserId { get; set; }
        public virtual User OwnerUser { get; set; } = null!;

        public ContextType ContextType { get; set; } = ContextType.Personal;
        public int? FamilyId { get; set; }
        public virtual Family? Family { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
