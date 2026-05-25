using GymManagementSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Infrastructure.Persistence.Configurations;

public class EquipmentMaintenanceRecordConfiguration : IEntityTypeConfiguration<EquipmentMaintenanceRecord>
{
    public void Configure(EntityTypeBuilder<EquipmentMaintenanceRecord> builder)
    {
        builder.ToTable("EquipmentMaintenanceRecords");

        builder.HasKey(record => record.Id);

        builder.Property(record => record.CreatedAt)
            .IsRequired();

        builder.Property(record => record.UpdatedAt);

        builder.Property(record => record.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(record => record.EquipmentId)
            .IsRequired();

        builder.Property(record => record.MaintenanceDate)
            .IsRequired();

        builder.Property(record => record.Description)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(record => record.Cost)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        builder.Property(record => record.Status)
            .IsRequired();

        builder.HasOne<Equipment>()
            .WithMany()
            .HasForeignKey(record => record.EquipmentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
