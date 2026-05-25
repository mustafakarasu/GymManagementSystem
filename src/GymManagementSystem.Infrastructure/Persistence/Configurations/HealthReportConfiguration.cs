using GymManagementSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Infrastructure.Persistence.Configurations;

public class HealthReportConfiguration : IEntityTypeConfiguration<HealthReport>
{
    public void Configure(EntityTypeBuilder<HealthReport> builder)
    {
        builder.ToTable("HealthReports");

        builder.HasKey(report => report.Id);

        builder.Property(report => report.CreatedAt)
            .IsRequired();

        builder.Property(report => report.UpdatedAt);

        builder.Property(report => report.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(report => report.MemberId)
            .IsRequired();

        builder.Property(report => report.ReportDate)
            .IsRequired();

        builder.Property(report => report.ExpireDate)
            .IsRequired();

        builder.Property(report => report.Status)
            .IsRequired();

        builder.Property(report => report.Description)
            .HasMaxLength(500);

        builder.HasOne<Member>()
            .WithMany()
            .HasForeignKey(report => report.MemberId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
