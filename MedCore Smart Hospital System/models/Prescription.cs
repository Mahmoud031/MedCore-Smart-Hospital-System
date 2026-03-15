namespace MedCoreSmartHospitalSystem.models
{
    public class Prescription
    {
        public int AppointmentId { get; set; }
        public int MedicationId { get; set; }
        public string Dosage { get; set; } = null!;
        public string Frequency { get; set; } = null!;

        public Appointment Appointment { get; set; } = null!;
        public Medication Medication { get; set; } = null!;

        public bool IsDeleted { get; set; }
        public DateTime LastModified { get; set; }
        public byte[] Version { get; set; } = null!;
    }
}