using ExpenseTrackerC_.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExpenseTrackerC_.Configurations
{
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.ToTable("Categories");

            builder.HasKey(c => c.CategoryId);

            builder.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(100);

            // A family can't have two custom categories with the same name.
            // (Global/system categories have FamilyId null, so this doesn't
            // constrain them against each other via this index.)
            builder.HasIndex(c => new { c.FamilyId, c.Name })
                .IsUnique();

            builder.HasOne(c => c.Family)
                .WithMany(f => f.CustomCategories)
                .HasForeignKey(c => c.FamilyId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
