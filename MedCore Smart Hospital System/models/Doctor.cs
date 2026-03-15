

namespace MedCoreSmartHospitalSystem.models
{
    public class Doctor : User
    {
        public int SpecialtyId { get; set; }
        public string LicenseNumber { get; set; } = null!;
        public DateTime HireDate { get; set; }
        public decimal HourRate { get; set; }

        public Specialty Specialty { get; set; } = null!;
        public ICollection<DoctorSchedule> DoctorSchedules { get; set; } = new HashSet<DoctorSchedule>();
    }
}