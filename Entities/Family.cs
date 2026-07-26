namespace ExpenseTrackerC_.Entities
{
    public class Family
    {
        public int FamilyId { get; set; }
        public required string Name { get; set; }
        public string? Description { get; set; }

        public Guid CreatedByUserId { get; set; }
        public virtual User CreatedByUser { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public virtual ICollection<FamilyMembership> Memberships { get; set; } = new List<FamilyMembership>();
        public virtual ICollection<FamilyInvite> Invites { get; set; } = new List<FamilyInvite>();
        public virtual ICollection<Expense> Expenses { get; set; } = new List<Expense>();
        public virtual ICollection<RecurringExpenseTemplate> RecurringTemplates { get; set; } = new List<RecurringExpenseTemplate>();
        public virtual ICollection<Goal> Goals { get; set; } = new List<Goal>();
        public virtual ICollection<Category> CustomCategories { get; set; } = new List<Category>();
    }
}
