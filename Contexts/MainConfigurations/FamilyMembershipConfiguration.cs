using ExpenseTrackerC_.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExpenseTrackerC_.Configurations
{
    public class FamilyMembershipConfiguration : IEntityTypeConfiguration<FamilyMembership>
    {
        public void Configure(EntityTypeBuilder<FamilyMembership> builder)
        {
            builder.ToTable("FamilyMemberships");

            builder.HasKey(m => m.FamilyMembershipId);

            // A user can only have one membership row per family.
            builder.HasIndex(m => new { m.FamilyId, m.UserId })
                .IsUnique();

            builder.Property(m => m.Role)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(20);

            builder.HasOne(m => m.Family)
                .WithMany(f => f.Memberships)
                .HasForeignKey(m => m.FamilyId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(m => m.User)
                .WithMany(u => u.FamilyMemberships)
                .HasForeignKey(m => m.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
