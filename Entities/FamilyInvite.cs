namespace ExpenseTrackerC_.Entities
{
    /// <summary>
    /// A shareable, expiring, single/multi-use invite link into a Family.
    /// Token should be generated with a cryptographically secure random
    /// generator (not a sequential id) so links can't be guessed/enumerated.
    /// </summary>
    public class FamilyInvite
    {
        public int FamilyInviteId { get; set; }

        public int FamilyId { get; set; }
        public virtual Family Family { get; set; } = null!;

        public required string Token { get; set; }

        public Guid CreatedByUserId { get; set; }
        public virtual User CreatedByUser { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime ExpiresAt { get; set; }

        /// <summary>Null = unlimited uses until expiry.</summary>
        public int? MaxUses { get; set; }
        public int UsesCount { get; set; } = 0;

        public bool IsRevoked { get; set; } = false;
    }
}
