namespace ExpenseTrackerC_.Enums
{
    /// <summary>
    /// Whether an Expense/Goal/RecurringTemplate belongs to a user's personal
    /// space or to a shared family. When Family, FamilyId must be set.
    /// </summary>
    public enum ContextType
    {
        Personal,
        Family,
    }
}
