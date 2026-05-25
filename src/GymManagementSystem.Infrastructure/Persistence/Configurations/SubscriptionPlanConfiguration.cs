using GymManagementSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Infrastructure.Persistence.Configurations;

public class SubscriptionPlanConfiguration : IEntityTypeConfiguration<SubscriptionPlan>
{
    public void Configure(EntityTypeBuilder<SubscriptionPlan> builder)
    {
        builder.ToTable("SubscriptionPlans");

        builder.HasKey(plan => plan.Id);

        builder.Property(plan => plan.CreatedAt)
            .IsRequired();

        builder.Property(plan => plan.UpdatedAt);

        builder.Property(plan => plan.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(plan => plan.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(plan => plan.Description)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(plan => plan.Price)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        builder.Property(plan => plan.DurationInDays)
            .IsRequired();

        builder.Property(plan => plan.IsActive)
            .IsRequired();
    }
}
