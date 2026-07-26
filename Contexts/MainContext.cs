using ExpenseTrackerC_.Configurations;
using ExpenseTrackerC_.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTrackerC_.Contexts
{
    public class MainContext : DbContext
    {
        public MainContext(DbContextOptions<MainContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users => Set<User>();
        public DbSet<Family> Families => Set<Family>();
        public DbSet<FamilyMembership> FamilyMemberships => Set<FamilyMembership>();
        public DbSet<FamilyInvite> FamilyInvites => Set<FamilyInvite>();
        public DbSet<MonthlyIncome> MonthlyIncomes => Set<MonthlyIncome>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Expense> Expenses => Set<Expense>();
        public DbSet<ExpenseParticipant> ExpenseParticipants => Set<ExpenseParticipant>();
        public DbSet<RecurringExpenseTemplate> RecurringExpenseTemplates => Set<RecurringExpenseTemplate>();
        public DbSet<Goal> Goals => Set<Goal>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(new UserConfiguration());
            modelBuilder.ApplyConfiguration(new PaymentConfiguration());
            modelBuilder.ApplyConfiguration(new TargetConfiguration());
            modelBuilder.ApplyConfiguration(new ExpenseConfiguration());
            modelBuilder.ApplyConfiguration(new FamilyConfiguration());
            modelBuilder.ApplyConfiguration(new FamilyMembershipConfiguration());
            modelBuilder.ApplyConfiguration(new FamilyInviteConfiguration());
            modelBuilder.ApplyConfiguration(new MonthlyIncomeConfiguration());
            modelBuilder.ApplyConfiguration(new CategoryConfiguration());
            modelBuilder.ApplyConfiguration(new ExpenseConfiguration());
            modelBuilder.ApplyConfiguration(new GoalConfiguration());
            modelBuilder.ApplyConfiguration(new ExpenseParticipantConfiguration());
        }
    }
}