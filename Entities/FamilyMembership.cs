using ExpenseTrackerC_.Enums;

namespace ExpenseTrackerC_.Entities
{
    /// <summary>Join entity: a User belonging to a Family, with a role.</summary>
    public class FamilyMembership
    {
        public int FamilyMembershipId { get; set; }

        public int FamilyId { get; set; }
        public virtual Family Family { get; set; } = null!;

        public Guid UserId { get; set; }
        public virtual User User { get; set; } = null!;

        public FamilyRole Role { get; set; } = FamilyRole.Member;

        public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
    }
}
