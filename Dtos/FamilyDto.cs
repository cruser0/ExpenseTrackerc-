namespace ExpenseTrackerC_.DTOs
{
    public class FamilyDto
    {
        public int FamilyId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public Guid CreatedByUserId { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class FamilyForCreationDto
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
    }

    public class FamilyForUpdateDto
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
