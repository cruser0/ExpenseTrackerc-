namespace ExpenseTrackerC_.Entities
{
    /// <summary>
    /// One row per participant per expense, regardless of split method. For a
    /// Personal expense this is a single row (the payer, ShareAmount = full
    /// Amount) so balance-calculation logic never has to special-case it.
    /// </summary>
    public class ExpenseParticipant
    {
        public int ExpenseParticipantId { get; set; }

        public int ExpenseId { get; set; }
        public virtual Expense Expense { get; set; } = null!;

        public Guid UserId { get; set; }
        public virtual User User { get; set; } = null!;

        public decimal ShareAmount { get; set; }
    }
}
