using MedCoreSmartHospitalSystem.models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MedCoreSmartHospitalSystem.Data.Configurations
{
    public class DoctorScheduleConfiguration : IEntityTypeConfiguration<DoctorSchedule>
    {
        public void Configure(EntityTypeBuilder<DoctorSchedule> builder)
        {
            builder.ToTable("DoctorSchedules");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.StartTime)
                .IsRequired();

            builder.Property(x => x.EndTime)
                .IsRequired();

            builder.Property(x => x.IsBooked)
                .HasDefaultValue(false);

            builder.ToTable(t =>
            {
                t.HasCheckConstraint("CK_DoctorSchedules_EndTime", "[EndTime] > [StartTime]");
            });

            builder.HasOne(x => x.Doctor)
                .WithMany(x => x.DoctorSchedules)
                .HasForeignKey(x => x.DoctorId)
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