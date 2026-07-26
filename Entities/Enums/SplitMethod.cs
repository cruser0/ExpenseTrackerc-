namespace ExpenseTrackerC_.Enums
{
    public enum SplitMethod
    {
        /// <summary>Only the payer pays; no participants owe anything.</summary>
        Personal,

        /// <summary>Split equally among all participants.</summary>
        Even,

        /// <summary>Split proportionally to each participant's income for the expense's month. Default.</summary>
        IncomeBased,

        /// <summary>Creator manually specifies each participant's share.</summary>
        Custom,
    }
}
