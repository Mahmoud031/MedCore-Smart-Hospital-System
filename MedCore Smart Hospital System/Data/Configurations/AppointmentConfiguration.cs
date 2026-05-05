using MedCoreSmartHospitalSystem.models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MedCoreSmartHospitalSystem.Data.Configurations
{
    public class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
    {
        public void Configure(EntityTypeBuilder<Appointment> builder)
        {
            builder.ToTable("Appointments");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Status)
                .HasConversion<string>()
                .IsRequired();

            builder.Property(x => x.CancellationReason)
                .HasMaxLength(500);

            builder.Property(x => x.DiagnosisTitle)
                .HasMaxLength(120);

            builder.Property(x => x.DiagnosisSummary)
                .HasMaxLength(1500);

            builder.Property(x => x.DoctorNotes)
                .HasMaxLength(3000);

            builder.Property(x => x.TreatmentPlan)
                .HasMaxLength(2000);

            builder.HasOne(x => x.Patient)
                .WithMany(x => x.Appointments)
                .HasForeignKey(x => x.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Schedule)
                .WithOne(x => x.Appointment)
                .HasForeignKey<Appointment>(x => x.ScheduleId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => x.ScheduleId)
                .IsUnique();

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