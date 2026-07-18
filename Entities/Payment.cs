namespace ExpenseTrackerC_.Entities
{
    public class Payment
    {
        public int PaymentId { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;

        public int UserId { get; set; }
        public virtual User User { get; set; } = new User();
    }
}
