namespace ExpenseTrackerC_.DTOs
{
    public class UserDto
    {
        public int UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        public JobDto? Job { get; set; }
        public ICollection<PaymentDto> Payments { get; set; } = new List<PaymentDto>();
        public ICollection<TargetDto> Targets { get; set; } = new List<TargetDto>();
        public ICollection<ExpenseDto> Expenses { get; set; } = new List<ExpenseDto>();
    }
    public class UserForCreationDto
    {
        public string Name { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string JobName { get; set; } = string.Empty;
        public decimal JobSalary { get; set; } = 0;
    }
}
