using MedCoreSmartHospitalSystem.models.Enums;

namespace MedCoreSmartHospitalSystem.models
{
    public abstract class User
    {
        public int Id { get; set; }

        public string FullName { get; set; } = string.Empty;
        public string NationalId { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;

        public DateTime DateOfBirth { get; set; }
        public Gender Gender { get; set; }
        public string? ProfileImage { get; set; }

        public bool IsDeleted { get; set; }
        public DateTime LastModified { get; set; }
        public byte[] Version { get; set; } = default!;
    }
}