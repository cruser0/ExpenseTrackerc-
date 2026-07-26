using ExpenseTrackerC_.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExpenseTrackerC_.Configurations
{
    public class ExpenseParticipantConfiguration : IEntityTypeConfiguration<ExpenseParticipant>
    {
        public void Configure(EntityTypeBuilder<ExpenseParticipant> builder)
        {
            builder.ToTable("ExpenseParticipants");

            builder.HasKey(p => p.ExpenseParticipantId);

            // A user can only appear once per expense.
            builder.HasIndex(p => new { p.ExpenseId, p.UserId })
                .IsUnique();

            builder.Property(p => p.ShareAmount)
                .IsRequired()
                .HasPrecision(18, 2);

            builder.HasOne(p => p.Expense)
                .WithMany(e => e.Participants)
                .HasForeignKey(p => p.ExpenseId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(p => p.User)
                .WithMany(u => u.ExpenseParticipations)
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
