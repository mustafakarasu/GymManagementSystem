using GymManagementSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Infrastructure.Persistence.Configurations;

public class SubscriptionConfiguration : IEntityTypeConfiguration<Subscription>
{
    public void Configure(EntityTypeBuilder<Subscription> builder)
    {
        builder.ToTable("Subscriptions");

        builder.HasKey(subscription => subscription.Id);

        builder.Property(subscription => subscription.CreatedAt)
            .IsRequired();

        builder.Property(subscription => subscription.UpdatedAt);

        builder.Property(subscription => subscription.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(subscription => subscription.MemberId)
            .IsRequired();

        builder.Property(subscription => subscription.SubscriptionPlanId)
            .IsRequired();

        builder.Property(subscription => subscription.StartDate)
            .IsRequired();

        builder.Property(subscription => subscription.EndDate)
            .IsRequired();

        builder.Property(subscription => subscription.Status)
            .IsRequired();

        builder.HasOne<Member>()
            .WithMany()
            .HasForeignKey(subscription => subscription.MemberId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<SubscriptionPlan>()
            .WithMany()
            .HasForeignKey(subscription => subscription.SubscriptionPlanId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
