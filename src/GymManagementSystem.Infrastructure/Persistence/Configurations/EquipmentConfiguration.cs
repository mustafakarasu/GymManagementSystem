using GymManagementSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Infrastructure.Persistence.Configurations;

public class EquipmentConfiguration : IEntityTypeConfiguration<Equipment>
{
    public void Configure(EntityTypeBuilder<Equipment> builder)
    {
        builder.ToTable("Equipments");

        builder.HasKey(equipment => equipment.Id);

        builder.Property(equipment => equipment.CreatedAt)
            .IsRequired();

        builder.Property(equipment => equipment.UpdatedAt);

        builder.Property(equipment => equipment.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(equipment => equipment.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(equipment => equipment.SerialNumber)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(equipment => equipment.PurchaseDate)
            .IsRequired();

        builder.Property(equipment => equipment.Status)
            .IsRequired();
    }
}
