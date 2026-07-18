using ExpenseTrackerC_.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExpenseTrackerC_.Configurations
{
    public class JobConfiguration : IEntityTypeConfiguration<Job>
    {
        public void Configure(EntityTypeBuilder<Job> builder)
        {
            builder.ToTable("Jobs");

            builder.HasKey(j => j.JobId);

            builder.Property(j => j.Title)
                .IsRequired()
                .HasMaxLength(150);

            builder.HasIndex(j => j.Title)
                .IsUnique();

            builder.Property(j => j.Description)
                .IsRequired()
                .HasMaxLength(1000);

            // One Job -> Many Users
            builder.HasMany(j => j.Users)
                .WithOne(u => u.Job)
                .HasForeignKey(u => u.JobId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}