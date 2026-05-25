using GymManagementSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Infrastructure.Persistence.Configurations;

public class MemberConfiguration : IEntityTypeConfiguration<Member>
{
    public void Configure(EntityTypeBuilder<Member> builder)
    {
        builder.ToTable("Members");

        builder.HasKey(member => member.Id);

        builder.Property(member => member.CreatedAt)
            .IsRequired();

        builder.Property(member => member.UpdatedAt);

        builder.Property(member => member.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(member => member.FirstName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(member => member.LastName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(member => member.PhoneNumber)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(member => member.Email)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(member => member.BirthDate)
            .IsRequired();

        builder.Property(member => member.RegistrationDate)
            .IsRequired();

        builder.Property(member => member.Status)
            .IsRequired();
    }
}
