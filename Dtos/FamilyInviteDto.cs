namespace ExpenseTrackerC_.DTOs
{
    public class FamilyInviteDto
    {
        public int FamilyInviteId { get; set; }
        public int FamilyId { get; set; }
        public string Token { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
        public int? MaxUses { get; set; }
        public int UsesCount { get; set; }
        public bool IsRevoked { get; set; }
    }

    public class FamilyInviteForCreationDto
    {
        /// <summary>How many hours until the invite link expires.</summary>
        public int ExpiresInHours { get; set; } = 72;

        /// <summary>Null = unlimited uses until expiry.</summary>
        public int? MaxUses { get; set; }
    }

    public class FamilyInviteAcceptDto
    {
        public string Token { get; set; } = string.Empty;
    }
}
