using AutoMapper;
using ExpenseTrackerC_.DTOs;
using ExpenseTrackerC_.Entities;

namespace ExpenseTrackerC_.Mapping
{
    public class MainProfile : Profile
    {
        public MainProfile()
        {
            // Job
            CreateMap<Job, JobDto>();
            CreateMap<JobForCreationDto, Job>();

            // Payment
            CreateMap<Payment, PaymentDto>();
            CreateMap<PaymentForCreationDto, Payment>();

            // Target
            CreateMap<Target, TargetDto>();
            CreateMap<TargetForCreationDto, Target>();

            // Expense (enums map automatically since they share member names)
            CreateMap<Expense, ExpenseDto>();
            CreateMap<ExpenseForCreationDto, Expense>();

            // User
            CreateMap<User, UserDto>();
            CreateMap<UserForCreationDto, User>();
        }
    }
}