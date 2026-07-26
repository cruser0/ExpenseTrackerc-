using ExpenseTrackerC_.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExpenseTrackerC_.Configurations
{
    public class GoalConfiguration : IEntityTypeConfiguration<Goal>
    {
        public void Configure(EntityTypeBuilder<Goal> builder)
        {
            builder.ToTable("Goals");

            builder.HasKey(g => g.GoalId);

            builder.Property(g => g.Title)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(g => g.TargetAmount)
                .IsRequired()
                .HasPrecision(18, 2);

            builder.Property(g => g.CurrentAmount)
                .IsRequired()
                .HasPrecision(18, 2);

            builder.Property(g => g.ContextType)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(20);

            builder.HasOne(g => g.OwnerUser)
                .WithMany(u => u.Goals)
                .HasForeignKey(g => g.OwnerUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(g => g.Family)
                .WithMany(f => f.Goals)
                .HasForeignKey(g => g.FamilyId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
