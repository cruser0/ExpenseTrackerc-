using ExpenseTrackerC_.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExpenseTrackerC_.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users");

            builder.HasKey(u => u.UserId);

            builder.Property(u => u.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(u => u.LastName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(u => u.Email)
                .IsRequired()
                .HasMaxLength(256);

            builder.HasIndex(u => u.Email)
                .IsUnique();

            builder.Property(u => u.Password)
                .IsRequired()
                .HasMaxLength(512);

            // FK to Job (see suggestion: added JobId to User entity)
            builder.Property(u => u.JobId)
                .IsRequired(false);

            // One User -> Many Payments
            builder.HasMany(u => u.Payments)
                .WithOne(p => p.User)
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Many-to-many: Users <-> Targets
            builder.HasMany(u => u.Targets)
                .WithMany(t => t.Users)
                .UsingEntity(j => j.ToTable("UserTargets"));

            // Many-to-many: Users <-> Expenses
            builder.HasMany(u => u.Expenses)
                .WithMany(e => e.Users)
                .UsingEntity(j => j.ToTable("UserExpenses"));

            builder.HasMany(u => u.PaidExpenses)
                .WithOne(e => e.PayingUser)
                .HasForeignKey(e => e.PayingUserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}