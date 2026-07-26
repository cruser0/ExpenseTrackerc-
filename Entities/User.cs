namespace ExpenseTrackerC_.Entities
{
    /// <summary>
    /// Local mirror of a Supabase-authenticated user. Id matches the Supabase
    /// auth "sub" claim (Guid) - no local password is ever stored. This row is
    /// created just-in-time on a user's first authenticated request.
    /// </summary>
    public class User
    {
        public Guid Id { get; set; }
        public required string Name { get; set; }
        public required string Email { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public virtual ICollection<FamilyMembership> FamilyMemberships { get; set; } = new List<FamilyMembership>();
        public virtual ICollection<MonthlyIncome> MonthlyIncomes { get; set; } = new List<MonthlyIncome>();
        public virtual ICollection<Expense> ExpensesPaid { get; set; } = new List<Expense>();
        public virtual ICollection<ExpenseParticipant> ExpenseParticipations { get; set; } = new List<ExpenseParticipant>();
        public virtual ICollection<RecurringExpenseTemplate> RecurringTemplatesCreated { get; set; } = new List<RecurringExpenseTemplate>();
        public virtual ICollection<Goal> Goals { get; set; } = new List<Goal>();
        public virtual ICollection<FamilyInvite> InvitesCreated { get; set; } = new List<FamilyInvite>();
    }
}
