using System.Security.Claims;

namespace ExpenseTrackerC_.Auth
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        private ClaimsPrincipal? User => _httpContextAccessor.HttpContext?.User;

        public bool IsAuthenticated => User?.Identity?.IsAuthenticated ?? false;

        public Guid UserId
        {
            get
            {
                var sub = User?.FindFirst("sub")?.Value
                    ?? User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                return Guid.TryParse(sub, out var id)
                    ? id
                    : throw new InvalidOperationException("No authenticated user id (sub claim) present.");
            }
        }

        public string Email =>
            User?.FindFirst("email")?.Value
            ?? User?.FindFirst(ClaimTypes.Email)?.Value
            ?? string.Empty;

        // Supabase doesn't put a display name in the JWT by default unless you've
        // added it via a custom Auth Hook / raw_user_meta_data claim mapping.
        // Falls back to email so provisioning always has *something* to store.
        public string Name =>
            User?.FindFirst("name")?.Value
            ?? User?.FindFirst("user_name")?.Value
            ?? Email;
    }
}
