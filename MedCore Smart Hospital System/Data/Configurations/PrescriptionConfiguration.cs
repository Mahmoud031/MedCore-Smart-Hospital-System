using MedCoreSmartHospitalSystem.models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MedCoreSmartHospitalSystem.Data.Configurations
{
    public class PrescriptionConfiguration : IEntityTypeConfiguration<Prescription>
    {
        public void Configure(EntityTypeBuilder<Prescription> builder)
        {
            builder.ToTable("Prescriptions");

            builder.HasKey(x => new { x.AppointmentId, x.MedicationId });

            builder.Property(x => x.Dosage)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.Frequency)
                .IsRequired()
                .HasMaxLength(100);

            builder.HasOne(x => x.Appointment)
                .WithMany(x => x.Prescriptions)
                .HasForeignKey(x => x.AppointmentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Medication)
                .WithMany(x => x.Prescriptions)
                .HasForeignKey(x => x.MedicationId)
                .OnDelete(DeleteBehavior.Restrict);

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