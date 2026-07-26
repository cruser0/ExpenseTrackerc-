using ExpenseTrackerC_.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExpenseTrackerC_.Configurations
{
    public class FamilyInviteConfiguration : IEntityTypeConfiguration<FamilyInvite>
    {
        public void Configure(EntityTypeBuilder<FamilyInvite> builder)
        {
            builder.ToTable("FamilyInvites");

            builder.HasKey(i => i.FamilyInviteId);

            builder.Property(i => i.Token)
                .IsRequired()
                .HasMaxLength(256);

            builder.HasIndex(i => i.Token)
                .IsUnique();

            builder.HasOne(i => i.Family)
                .WithMany(f => f.Invites)
                .HasForeignKey(i => i.FamilyId)
                .OnDelete(DeleteBehavior.Cascade);

            // Restrict: deleting a user shouldn't silently invalidate invites they created.
            builder.HasOne(i => i.CreatedByUser)
                .WithMany(u => u.InvitesCreated)
                .HasForeignKey(i => i.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
