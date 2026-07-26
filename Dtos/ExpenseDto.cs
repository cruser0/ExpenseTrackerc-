using ExpenseTrackerC_.Enums;

namespace ExpenseTrackerC_.DTOs
{
    public class ExpenseParticipantDto
    {
        public Guid UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public decimal ShareAmount { get; set; }
    }

    public class ExpenseDto
    {
        public int ExpenseId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }

        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;

        public Guid PayerId { get; set; }
        public string PayerName { get; set; } = string.Empty;

        public ContextType ContextType { get; set; }
        public int? FamilyId { get; set; }

        public SplitMethod SplitMethod { get; set; }
        public int? RecurringExpenseTemplateId { get; set; }

        public List<ExpenseParticipantDto> Participants { get; set; } = new();
    }

    /// <summary>
    /// Note: ContextType/FamilyId are deliberately NOT here. Since context is
    /// stateless, the active context comes from the request (e.g. an
    /// X-Context-Id header) and is resolved + membership-checked server-side -
    /// never trusted from the request body.
    /// </summary>
    public class ExpenseForCreationDto
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; } = DateTime.UtcNow;

        public int CategoryId { get; set; }

        /// <summary>Defaults to the current user if not set (only meaningful in a Family context).</summary>
        public Guid? PayerId { get; set; }

        public SplitMethod SplitMethod { get; set; } = SplitMethod.IncomeBased;

        /// <summary>Used for Even and IncomeBased splits - who participates. Shares are computed server-side.</summary>
        public List<Guid>? ParticipantUserIds { get; set; }

        /// <summary>Used only for Custom split - explicit share per participant. Must sum to Amount.</summary>
        public List<ExpenseParticipantShareForCreationDto>? CustomShares { get; set; }
    }

    public class ExpenseParticipantShareForCreationDto
    {
        public Guid UserId { get; set; }
        public decimal ShareAmount { get; set; }
    }
}
