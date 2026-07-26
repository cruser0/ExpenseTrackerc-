using AutoMapper;
using ExpenseTrackerC_.DTOs;
using ExpenseTrackerC_.Entities;

namespace ExpenseTrackerC_.Mapping
{
    public class MainProfile : Profile
    {
        public MainProfile()
        {
            CreateMap<User, UserDto>();
            CreateMap<UserForUpdateDto, User>();

            CreateMap<Family, FamilyDto>();
            CreateMap<FamilyForCreationDto, Family>();
            CreateMap<FamilyForUpdateDto, Family>();

            CreateMap<FamilyMembership, FamilyMemberDto>()
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.User.Id))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.User.Name))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.User.Email));

            CreateMap<FamilyInvite, FamilyInviteDto>();

            CreateMap<MonthlyIncome, MonthlyIncomeDto>();

            CreateMap<Category, CategoryDto>();
            CreateMap<CategoryForCreationDto, Category>();

            CreateMap<Expense, ExpenseDto>()
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name))
                .ForMember(dest => dest.PayerName, opt => opt.MapFrom(src => src.Payer.Name));

            CreateMap<ExpenseParticipant, ExpenseParticipantDto>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User.Name));

            CreateMap<RecurringExpenseTemplate, RecurringExpenseTemplateDto>()
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name));

            CreateMap<Goal, GoalDto>();
            CreateMap<GoalForCreationDto, Goal>();
        }
    }
}