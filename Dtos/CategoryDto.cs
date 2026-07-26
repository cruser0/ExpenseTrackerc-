namespace ExpenseTrackerC_.DTOs
{
    public class CategoryDto
    {
        public int CategoryId { get; set; }
        public string Name { get; set; } = string.Empty;
        public bool IsSystemDefined { get; set; }
        public int? FamilyId { get; set; }
    }

    public class CategoryForCreationDto
    {
        public string Name { get; set; } = string.Empty;
    }
}
