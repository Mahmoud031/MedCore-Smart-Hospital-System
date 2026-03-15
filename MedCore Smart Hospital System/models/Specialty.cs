

namespace MedCoreSmartHospitalSystem.models
{
    public class Specialty
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Image { get; set; }
        public string? Description { get; set; }

        public ICollection<Doctor> Doctors { get; set; } = new HashSet<Doctor>();

        public bool IsDeleted { get; set; }
        public DateTime LastModified { get; set; }
        public byte[] Version { get; set; } = null!;
    }
}