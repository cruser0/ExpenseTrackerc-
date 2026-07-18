using ExpenseTrackerC_.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExpenseTrackerC_.Configurations
{
    public class TargetConfiguration : IEntityTypeConfiguration<Target>
    {
        public void Configure(EntityTypeBuilder<Target> builder)
        {
            builder.ToTable("Targets");

            builder.HasKey(t => t.TargetId);

            builder.Property(t => t.Description)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(t => t.TargetAmount)
                .IsRequired()
                .HasPrecision(18, 2);

            builder.Property(t => t.AmountInvested)
                .IsRequired()
                .HasPrecision(18, 2);

            builder.Property(t => t.DayOfMonth);

            builder.Property(t => t.TargetDate);

            // Many-to-many relationship configured from the User side.
        }
    }
}