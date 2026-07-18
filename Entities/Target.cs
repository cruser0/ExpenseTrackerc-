namespace ExpenseTrackerC_.Entities
{
    public class Target
    {
        public int TargetId { get; set; }
        public string Description { get; set; }
        public decimal TargetAmount { get; set; }
        public decimal AmountInvested { get; set; }
        public int? DayOfMonth { get; set; }
        public DateTime? TargetDate { get; set; }

        public virtual ICollection<User> Users { get; set; } = new List<User>();
    }
}
