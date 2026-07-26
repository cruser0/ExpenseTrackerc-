using ExpenseTrackerC_.Common;

namespace ExpenseTrackerC_.ContextResolution
{
    public interface IActiveContextAccessor
    {
        /// <summary>
        /// Resolves and validates the active context from the current request's
        /// X-Context-Id header. Fails with Validation if the header is malformed,
        /// or Forbidden if the current user isn't a member of the requested family.
        /// Result is cached for the lifetime of the request (this service is scoped).
        /// </summary>
        Task<Result<ActiveContext>> GetActiveContextAsync();
    }
}
