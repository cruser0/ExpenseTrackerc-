using ExpenseTrackerC_.DTOs;
using ExpenseTrackerC_.Services.Implementable;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTrackerC_.Controllers
{
    public class UserController : Controller
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        [Route("users")]
        public async Task<IActionResult> Get([FromQuery]List<string> emails)
        {
            var users = await _userService.GetUsersAsync(emails);

            return Ok(users);
        }

        [HttpPost]
        [Route("users")]
        public async Task<IActionResult> Create([FromBody] UserForCreationDto userDto)
        {
            var result = await _userService.CreateUser(userDto);

            if (!result)
            {
                return BadRequest("Failed to create user.");
            }

            return Ok(result);
        }
    }
}
