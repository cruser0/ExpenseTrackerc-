namespace ExpenseTrackerC_.Entities
{
    /// <summary>
    /// Extensible category list. System-seeded categories have FamilyId null
    /// and IsSystemDefined true; a family can add its own custom categories.
    /// </summary>
    public class Category
    {
        public int CategoryId { get; set; }
        public required string Name { get; set; }
        public bool IsSystemDefined { get; set; } = false;

        /// <summary>Null for global/system categories; set for a family's custom category.</summary>
        public int? FamilyId { get; set; }
        public virtual Family? Family { get; set; }

        public virtual ICollection<Expense> Expenses { get; set; } = new List<Expense>();
        public virtual ICollection<RecurringExpenseTemplate> RecurringTemplates { get; set; } = new List<RecurringExpenseTemplate>();
    }
}
