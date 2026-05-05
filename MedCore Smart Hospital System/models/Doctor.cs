using MedCoreSmartHospitalSystem.models.Enums;

namespace MedCoreSmartHospitalSystem.models
{
    public class Doctor : User
    {
        public int SpecialtyId { get; set; }
        public string LicenseNumber { get; set; } = string.Empty;
        public DateTime HireDate { get; set; }
        public decimal HourRate { get; set; }

        public int YearsOfExperience { get; set; }
        public string? Bio { get; set; }

        public Specialty? Specialty { get; set; }
        public ICollection<DoctorSchedule> DoctorSchedules { get; set; } = new List<DoctorSchedule>();
    }
}