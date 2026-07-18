using ExpenseTrackerC_.DTOs;
using ExpenseTrackerC_.Entities;

namespace ExpenseTrackerC_.Services.Implementable
{
    public interface IUserService
    {
        Task<IEnumerable<UserDto>> GetUsersAsync(IEnumerable<string> emails);

        Task<bool> CreateUser(UserForCreationDto userDto);

    }
}
