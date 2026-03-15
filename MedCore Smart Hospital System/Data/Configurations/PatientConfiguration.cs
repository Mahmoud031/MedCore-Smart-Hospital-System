using MedCoreSmartHospitalSystem.models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MedCoreSmartHospitalSystem.Data.Configurations
{
    public class PatientConfiguration : IEntityTypeConfiguration<Patient>
    {
        public void Configure(EntityTypeBuilder<Patient> builder)
        {
            builder.Property(x => x.BloodType)
                .HasConversion<string>()
                .IsRequired();

            builder.OwnsOne(x => x.Allergies, owned =>
            {
                owned.Property(a => a.AllergyNotes)
                    .HasColumnName("AllergyNotes")
                    .HasMaxLength(500);

                owned.Property(a => a.HasDrugAllergy)
                    .HasColumnName("HasDrugAllergy");

                owned.Property(a => a.HasFoodAllergy)
                    .HasColumnName("HasFoodAllergy");
            });

            builder.OwnsOne(x => x.ChronicConditions, owned =>
            {
                owned.Property(c => c.HasDiabetes)
                    .HasColumnName("HasDiabetes");

                owned.Property(c => c.HasHypertension)
                    .HasColumnName("HasHypertension");

                owned.Property(c => c.Notes)
                    .HasColumnName("ChronicConditionNotes")
                    .HasMaxLength(500);
            });
        }
    }
}