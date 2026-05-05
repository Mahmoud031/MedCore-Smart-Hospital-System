
using MedCoreSmartHospitalSystem.models.Enums;

namespace MedCoreSmartHospitalSystem.models
{
    public class Appointment
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public int ScheduleId { get; set; }
        public AppointmentStatus Status { get; set; }
        public string? CancellationReason { get; set; }

        public string? DiagnosisTitle { get; set; }
        public string? DiagnosisSummary { get; set; }
        public string? DoctorNotes { get; set; }
        public string? TreatmentPlan { get; set; }
        public DateTime? FollowUpDate { get; set; }

        public Patient Patient { get; set; } = null!;
        public DoctorSchedule Schedule { get; set; } = null!;
        public ICollection<Prescription> Prescriptions { get; set; } = new HashSet<Prescription>();

        public bool IsDeleted { get; set; }
        public DateTime LastModified { get; set; }
        public byte[] Version { get; set; } = null!;
    }
}