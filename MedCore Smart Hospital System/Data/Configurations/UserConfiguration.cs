using MedCoreSmartHospitalSystem.models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MedCoreSmartHospitalSystem.Data.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users");

            builder.HasKey(u => u.Id);

            builder.Property(u => u.FullName)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(u => u.NationalId)
                .IsRequired()
                .HasMaxLength(14);

            builder.Property(u => u.Email)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(u => u.PasswordHash)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(u => u.ProfileImage)
                .HasMaxLength(500);

            builder.Property(u => u.Gender)
                .HasConversion<string>()
                .HasMaxLength(20);

            builder.Property(u => u.IsDeleted)
                .HasDefaultValue(false);

            builder.Property(u => u.LastModified)
                .HasDefaultValueSql("GETUTCDATE()");

            builder.Property(u => u.Version)
                .IsRowVersion();

            builder.Property<DateTime>("CreatedAt")
                .HasDefaultValueSql("GETUTCDATE()");

            builder.HasIndex(u => u.NationalId)
                .IsUnique()
                .HasFilter("[IsDeleted] = 0");

            builder.HasIndex(u => u.Email)
                .IsUnique()
                .HasFilter("[IsDeleted] = 0");

            builder.HasCheckConstraint("CK_Users_DateOfBirth", "[DateOfBirth] < GETUTCDATE()");

            builder.HasDiscriminator<string>("UserType")
                .HasValue<Doctor>("Doctor")
                .HasValue<Patient>("Patient");
        }
    }
}