using ExpenseTrackerC_.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExpenseTrackerC_.Configurations
{
    public class FamilyConfiguration : IEntityTypeConfiguration<Family>
    {
        public void Configure(EntityTypeBuilder<Family> builder)
        {
            builder.ToTable("Families");

            builder.HasKey(f => f.FamilyId);

            builder.Property(f => f.Name)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(f => f.Description)
                .HasMaxLength(1000);

            // Restrict: don't let deleting a user silently delete families they created.
            builder.HasOne(f => f.CreatedByUser)
                .WithMany()
                .HasForeignKey(f => f.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
