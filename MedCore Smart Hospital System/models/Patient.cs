
using MedCoreSmartHospitalSystem.models.Enums;
using MedCoreSmartHospitalSystem.models.Owned;

namespace MedCoreSmartHospitalSystem.models
{
    public class Patient : User
    {
        public BloodType BloodType { get; set; }
        public AllergyInfo Allergies { get; set; } = new();
        public ChronicConditionInfo ChronicConditions { get; set; } = new();

        public ICollection<Appointment> Appointments { get; set; } = new HashSet<Appointment>();
    }
}