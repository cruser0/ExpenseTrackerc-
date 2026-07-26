using ExpenseTrackerC_.ContextResolution;
using ExpenseTrackerC_.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTrackerC_.Controllers
{
    [ApiController]
    [Route("api/context")]
    [Authorize]
    public class ContextController : ControllerBase
    {
        private readonly IActiveContextAccessor _activeContext;

        public ContextController(IActiveContextAccessor activeContext)
        {
            _activeContext = activeContext;
        }

        /// <summary>
        /// Smoke test for context resolution. Try it with no X-Context-Id header,
        /// with X-Context-Id: personal, with a family id you belong to, and with
        /// one you don't - should see Personal, Personal, Family, and 403 respectively.
        /// </summary>
        [HttpGet("active")]
        public async Task<IActionResult> GetActive()
        {
            var result = await _activeContext.GetActiveContextAsync();

            if (!result.IsSuccess)
            {
                return result.ToErrorActionResult();
            }

            return Ok(new
            {
                contextType = result.Value!.ContextType.ToString(),
                familyId = result.Value.FamilyId,
            });
        }
    }
}
