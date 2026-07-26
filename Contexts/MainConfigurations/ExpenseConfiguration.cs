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

            builder.Property(e => e.Title)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(e => e.Description)
                .HasMaxLength(1000);

            builder.Property(e => e.Amount)
                .IsRequired()
                .HasPrecision(18, 2);

            builder.Property(e => e.ContextType)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(20);

            builder.Property(e => e.SplitMethod)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(20);

            builder.HasOne(e => e.Category)
                .WithMany(c => c.Expenses)
                .HasForeignKey(e => e.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // Restrict: never let deleting a user cascade-delete expenses they paid for.
            builder.HasOne(e => e.Payer)
                .WithMany(u => u.ExpensesPaid)
                .HasForeignKey(e => e.PayerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Cascade from Family only (not from User) - avoids multiple cascade paths.
            builder.HasOne(e => e.Family)
                .WithMany(f => f.Expenses)
                .HasForeignKey(e => e.FamilyId)
                .OnDelete(DeleteBehavior.Cascade);

            // If the originating template is deleted, keep the historical expense
            // but unlink it rather than deleting real financial history.
            builder.HasOne(e => e.RecurringExpenseTemplate)
                .WithMany(r => r.GeneratedExpenses)
                .HasForeignKey(e => e.RecurringExpenseTemplateId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
