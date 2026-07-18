using ExpenseTrackerC_.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExpenseTrackerC_.Configurations
{
    public class ExpenseConfiguration : IEntityTypeConfiguration<Expense>
    {
        public void Configure(EntityTypeBuilder<Expense> builder)
        {
            builder.ToTable("Expenses");

            builder.HasKey(e => e.ExpenseId);

            builder.Property(e => e.Description)
                .HasMaxLength(500);

            builder.Property(e => e.Amount)
                .IsRequired()
                .HasPrecision(18, 2);

            builder.Property(e => e.Date)
                .IsRequired();

            builder.Property(e => e.ExpenseType)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(20);

            builder.Property(e => e.RecurringExpenseType)
                .HasConversion<string>()
                .HasMaxLength(20);

            builder.Property(e => e.ExpenseCategory)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(30);

            builder.Property(e => e.PaymentMode)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(30);

            // Many-to-many relationship configured from the User side.
        }
    }
}