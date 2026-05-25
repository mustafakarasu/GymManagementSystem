using GymManagementSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Infrastructure.Persistence.Configurations;

public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.ToTable("Payments");

        builder.HasKey(payment => payment.Id);

        builder.Property(payment => payment.CreatedAt)
            .IsRequired();

        builder.Property(payment => payment.UpdatedAt);

        builder.Property(payment => payment.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(payment => payment.MemberId)
            .IsRequired();

        builder.Property(payment => payment.SubscriptionId)
            .IsRequired();

        builder.Property(payment => payment.Amount)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        builder.Property(payment => payment.PaymentDate)
            .IsRequired();

        builder.Property(payment => payment.PaymentMethod)
            .IsRequired();

        builder.Property(payment => payment.Status)
            .IsRequired();

        builder.Property(payment => payment.Description)
            .HasMaxLength(500);

        builder.HasOne<Member>()
            .WithMany()
            .HasForeignKey(payment => payment.MemberId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Subscription>()
            .WithMany()
            .HasForeignKey(payment => payment.SubscriptionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
