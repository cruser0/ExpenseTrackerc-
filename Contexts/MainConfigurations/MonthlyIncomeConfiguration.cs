using ExpenseTrackerC_.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExpenseTrackerC_.Configurations
{
    public class MonthlyIncomeConfiguration : IEntityTypeConfiguration<MonthlyIncome>
    {
        public void Configure(EntityTypeBuilder<MonthlyIncome> builder)
        {
            builder.ToTable("MonthlyIncomes");

            builder.HasKey(m => m.MonthlyIncomeId);

            // One income record per user per calendar month.
            builder.HasIndex(m => new { m.UserId, m.Year, m.Month })
                .IsUnique();

            builder.Property(m => m.Amount)
                .IsRequired()
                .HasPrecision(18, 2);

            builder.HasOne(m => m.User)
                .WithMany(u => u.MonthlyIncomes)
                .HasForeignKey(m => m.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
