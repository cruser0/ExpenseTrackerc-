using ExpenseTrackerC_.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExpenseTrackerC_.Configurations
{
    public class RecurringExpenseTemplateConfiguration : IEntityTypeConfiguration<RecurringExpenseTemplate>
    {
        public void Configure(EntityTypeBuilder<RecurringExpenseTemplate> builder)
        {
            builder.ToTable("RecurringExpenseTemplates");

            builder.HasKey(r => r.RecurringExpenseTemplateId);

            builder.Property(r => r.Title)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(r => r.Description)
                .HasMaxLength(500);

            builder.Property(r => r.Amount)
                .IsRequired()
                .HasPrecision(18, 2);

            builder.Property(r => r.ContextType)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(20);

            builder.Property(r => r.Frequency)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(20);

            builder.HasOne(r => r.Category)
                .WithMany(c => c.RecurringTemplates)
                .HasForeignKey(r => r.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // Restrict: deleting a user shouldn't silently delete/orphan their recurring templates.
            builder.HasOne(r => r.CreatedByUser)
                .WithMany(u => u.RecurringTemplatesCreated)
                .HasForeignKey(r => r.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Cascade from Family: deleting a family removes its recurring templates.
            // (Only one cascade path converges here - via Family, not via User - so
            // this doesn't trigger EF's multiple-cascade-paths error.)
            builder.HasOne(r => r.Family)
                .WithMany(f => f.RecurringTemplates)
                .HasForeignKey(r => r.FamilyId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
