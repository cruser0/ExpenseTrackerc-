using ExpenseTrackerC_.Enums;

namespace ExpenseTrackerC_.ContextResolution
{
    /// <summary>The resolved, validated context a request is operating in.</summary>
    public class ActiveContext
    {
        public required ContextType ContextType { get; init; }

        /// <summary>Set only when ContextType is Family, and only after confirming the current user is a member.</summary>
        public int? FamilyId { get; init; }

        public static ActiveContext Personal() => new() { ContextType = ContextType.Personal, FamilyId = null };

        public static ActiveContext Family(int familyId) => new() { ContextType = ContextType.Family, FamilyId = familyId };
    }
}
