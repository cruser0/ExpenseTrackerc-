namespace ExpenseTrackerC_.Entities
{
    public class User
    {
        public int UserId { get; set; }
        public string Name { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }

        public int? JobId { get; set; }

        public virtual Job? Job { get; set; }

        public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
        public virtual ICollection<Target> Targets { get; set; } = new List<Target>();
        public virtual ICollection<Expense> Expenses { get; set; } = new List<Expense>();
        public virtual ICollection<Expense> PaidExpenses { get; set; } = new List<Expense>();
    }
}
