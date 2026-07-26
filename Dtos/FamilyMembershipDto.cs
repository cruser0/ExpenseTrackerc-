using ExpenseTrackerC_.Enums;

namespace ExpenseTrackerC_.DTOs
{
    /// <summary>A family member as seen in a family's member list.</summary>
    public class FamilyMemberDto
    {
        public Guid UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public FamilyRole Role { get; set; }
        public DateTime JoinedAt { get; set; }
    }
}
