using MedCoreSmartHospitalSystem.models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MedCoreSmartHospitalSystem.Data.Configurations
{
    public class MedicationConfiguration : IEntityTypeConfiguration<Medication>
    {
        public void Configure(EntityTypeBuilder<Medication> builder)
        {
            builder.ToTable("Medications");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.GenericName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.IsDeleted)
                .HasDefaultValue(false);

            builder.Property(x => x.LastModified)
                .HasDefaultValueSql("GETDATE()");

            builder.Property(x => x.Version)
                .IsRowVersion();

            builder.Property<DateTime>("CreatedAt")
                .HasDefaultValueSql("GETDATE()");
        }
    }
}