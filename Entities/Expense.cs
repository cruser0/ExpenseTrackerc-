namespace ExpenseTrackerC_.Entities
{
    public class Expense
    {
        public int ExpenseId { get; set; }
        public string? Description { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;

        public int PayingUserId { get; set; }

        public ExpenseType ExpenseType { get; set; } = ExpenseType.OneTime;

        public PaymentMode PaymentMode { get; set; } = PaymentMode.Proportional;

        public RecurringExpenseType? RecurringExpenseType { get; set; } = null;

        public ExpenseCategory ExpenseCategory { get; set; } = ExpenseCategory.Other;

        public virtual User PayingUser { get; set; } = new User();

        public virtual ICollection<User> Users { get; set; } = new List<User>();
    }
    public enum PaymentMode
    {
        OnePerson,
        Split,
        Proportional,
    }   
    public enum ExpenseType
    {
        OneTime,
        Recurring,
        PayDebt,
    }

    public enum RecurringExpenseType
    {
        Daily,
        Weekly,
        Monthly,
        Yearly,
    }

    public enum ExpenseCategory
    {
        Bill,
        Grocery,
        Rent,
        Entertainment,
        HouseRennovation,
        Vacation,
        Other,
    }
}
