using AutoMapper;
using ExpenseTrackerC_.Contexts;
using ExpenseTrackerC_.DTOs;
using ExpenseTrackerC_.Entities;
using ExpenseTrackerC_.Services.Implementable;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTrackerC_.Services
{
    public class UserService : IUserService
    {
        private readonly MainContext _context;
        private readonly IMapper _mapper;

        public UserService(MainContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public Task<bool> CreateUser(UserForCreationDto userDto)
        {
            if (userDto == null)
            {
                return Task.FromResult(false);
            }

            if (
                string.IsNullOrEmpty(userDto.Email) ||
                string.IsNullOrEmpty(userDto.Name) ||
                string.IsNullOrEmpty(userDto.LastName) ||
                string.IsNullOrEmpty(userDto.Password))
            {
                return Task.FromResult(false);
            }

            if (string.IsNullOrEmpty(userDto.JobName) || userDto.JobSalary <= 0)
            {
                return Task.FromResult(false);
            }
            var existingUser = _context.Users.FirstOrDefault(u => u.Email == userDto.Email);
            
            if ( existingUser != null)
            {
                return Task.FromResult(false);
            }

            User user = _mapper.Map<User>(userDto);

            var job = _context.Jobs.FirstOrDefault(j => j.Title == userDto.JobName);

            if (job is null)
            {
                Job newJob = new Job
                {
                    Title = userDto.JobName,
                    Description = $"Job for {userDto.JobName}",
                    Users = new List<User> { user }
                };
                user.JobId = newJob.JobId;
                _context.Jobs.Add(newJob);
            }
            else
            {
                user.JobId = job.JobId;
            }

            Payment initialPayment = new Payment
            {
                Amount = userDto.JobSalary,
                User = user,
                Date = DateTime.UtcNow
            };

            _context.Users.Add(user);
            _context.Payments.Add(initialPayment);
            _context.SaveChanges();

            // Additional validation and user creation logic would go here
            return Task.FromResult(true);
        }

        public async Task<IEnumerable<UserDto>> GetUsersAsync(IEnumerable<string> emails)
        {
            if(emails == null || !emails.Any())
            {
                return [];
            }
            var users = await
                _context.Users
                .Include(x => x.Job)
                .Include(x => x.Payments).Where(u => emails.Contains(u.Email)).ToListAsync();
            
            return users.Select(u => _mapper.Map<UserDto>(u));
        }
    }
}
