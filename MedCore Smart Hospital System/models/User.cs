using MedCoreSmartHospitalSystem.models.Enums;

namespace MedCoreSmartHospitalSystem.models
{
    public abstract class User
    {
        public int Id { get; set; }
        public string FullName { get; set; } = null!;
        public string NationalId { get; set; } = null!;
        public DateTime DateOfBirth { get; set; }
        public Gender Gender { get; set; }
        public string? ProfileImage { get; set; }

        public bool IsDeleted { get; set; }
        public DateTime LastModified { get; set; }
        public byte[] Version { get; set; } = null!;
    }
}