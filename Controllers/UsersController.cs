using ExpenseTrackerC_.Auth;
using ExpenseTrackerC_.Contexts;
using ExpenseTrackerC_.DTOs;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTrackerC_.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UsersController : ControllerBase
    {
        private readonly MainContext _db;
        private readonly ICurrentUserService _currentUser;
        private readonly IMapper _mapper;

        public UsersController(MainContext db, ICurrentUserService currentUser, IMapper mapper)
        {
            _db = db;
            _currentUser = currentUser;
            _mapper = mapper;
        }

        /// <summary>
        /// Returns the authenticated user's own profile. Useful as a smoke test:
        /// a 200 here confirms JWT validation AND just-in-time provisioning both worked.
        /// </summary>
        [Authorize]
        [HttpGet("me")]
        public async Task<ActionResult<UserDto>> GetMe()
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == _currentUser.UserId);

            if (user is null)
            {
                // Shouldn't happen - UserProvisioningMiddleware runs before this executes.
                return NotFound();
            }

            return Ok(_mapper.Map<UserDto>(user));
        }
    }
}
