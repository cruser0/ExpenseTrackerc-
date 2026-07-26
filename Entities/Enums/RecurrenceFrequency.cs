namespace ExpenseTrackerC_.Enums
{
    // Only Monthly is supported today; Weekly/Yearly are placeholders so the
    // generation job and DTOs don't need to change shape when they're added.
    public enum RecurrenceFrequency
    {
        Monthly,
        Weekly,
        Yearly,
    }
}
