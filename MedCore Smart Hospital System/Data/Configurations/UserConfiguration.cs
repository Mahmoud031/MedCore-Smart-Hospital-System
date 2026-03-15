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

            builder.HasKey(x => x.Id);

            builder.Property(x => x.FullName)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(x => x.NationalId)
                .IsRequired()
                .HasMaxLength(14);

            builder.HasIndex(x => x.NationalId)
                .IsUnique();

            builder.Property(x => x.ProfileImage)
                .HasMaxLength(500);

            builder.Property(x => x.Gender)
                .HasConversion<string>()
                .IsRequired();

            builder.Property(x => x.DateOfBirth)
                .IsRequired();

            builder.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Users_DateOfBirth", "[DateOfBirth] < GETDATE()");
            });

            builder.Property(x => x.IsDeleted)
                .HasDefaultValue(false);

            builder.Property(x => x.LastModified)
                .HasDefaultValueSql("GETDATE()");

            builder.Property(x => x.Version)
                .IsRowVersion();

            builder.Property<DateTime>("CreatedAt")
                .HasDefaultValueSql("GETDATE()");

            builder.HasDiscriminator<string>("UserType")
                .HasValue<Doctor>("Doctor")
                .HasValue<Patient>("Patient");
        }
    }
}