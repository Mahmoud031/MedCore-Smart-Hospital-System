

namespace MedCoreSmartHospitalSystem.models
{
    public class Medication
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string GenericName { get; set; } = null!;

        public ICollection<Prescription> Prescriptions { get; set; } = new HashSet<Prescription>();

        public bool IsDeleted { get; set; }
        public DateTime LastModified { get; set; }
        public byte[] Version { get; set; } = null!;
    }
}