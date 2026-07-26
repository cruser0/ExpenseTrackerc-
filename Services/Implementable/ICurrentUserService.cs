namespace ExpenseTrackerC_.Auth
{
    /// <summary>Reads the identity of the currently authenticated user from the validated JWT claims.</summary>
    public interface ICurrentUserService
    {
        bool IsAuthenticated { get; }
        Guid UserId { get; }
        string Email { get; }
        string Name { get; }
    }
}
