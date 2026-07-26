using ExpenseTrackerC_.Auth;
using ExpenseTrackerC_.Common;
using ExpenseTrackerC_.Contexts;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTrackerC_.ContextResolution
{
    public class ActiveContextAccessor : IActiveContextAccessor
    {
        public const string HeaderName = "X-Context-Id";

        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly MainContext _db;
        private readonly ICurrentUserService _currentUser;

        // Cached per-request: this service is registered scoped, so this only
        // gets computed (and only hits the DB) once no matter how many times
        // a controller/service calls GetActiveContextAsync during one request.
        private Result<ActiveContext>? _cached;

        public ActiveContextAccessor(
            IHttpContextAccessor httpContextAccessor,
            MainContext db,
            ICurrentUserService currentUser)
        {
            _httpContextAccessor = httpContextAccessor;
            _db = db;
            _currentUser = currentUser;
        }

        public async Task<Result<ActiveContext>> GetActiveContextAsync()
        {
            if (_cached is not null)
            {
                return _cached;
            }

            var headerValue = _httpContextAccessor.HttpContext?.Request.Headers[HeaderName].FirstOrDefault();

            // No header, or explicit "personal" -> Personal context. This is the default
            // so existing/simple clients that never send the header still work.
            if (string.IsNullOrWhiteSpace(headerValue) || headerValue.Equals("personal", StringComparison.OrdinalIgnoreCase))
            {
                _cached = Result<ActiveContext>.Success(ActiveContext.Personal());
                return _cached;
            }

            if (!int.TryParse(headerValue, out var familyId))
            {
                _cached = Result<ActiveContext>.Failure(
                    $"Invalid {HeaderName} header value '{headerValue}'. Expected 'personal' or a family id.",
                    ErrorType.Validation);
                return _cached;
            }

            var isMember = await _db.FamilyMemberships
                .AnyAsync(m => m.FamilyId == familyId && m.UserId == _currentUser.UserId);

            if (!isMember)
            {
                _cached = Result<ActiveContext>.Failure(
                    "You are not a member of the requested family.",
                    ErrorType.Forbidden);
                return _cached;
            }

            _cached = Result<ActiveContext>.Success(ActiveContext.Family(familyId));
            return _cached;
        }
    }
}
