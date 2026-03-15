using MedCoreSmartHospitalSystem.Data;
using MedCoreSmartHospitalSystem.models;
using MedCoreSmartHospitalSystem.models.Enums;
using MedCoreSmartHospitalSystem.models.Owned;
using Microsoft.EntityFrameworkCore;

var options = new DbContextOptionsBuilder<AppDbContext>()
    .UseSqlServer("Server=.;Database=MedCoreSmartHospitalSystemDb;Trusted_Connection=True;TrustServerCertificate=True")
    .Options;

using var db = new AppDbContext(options);

// Test DB connection
if (db.Database.CanConnect())
{
    Console.WriteLine("Database Connected Successfully");
}
else
{
    Console.WriteLine("Database Connection Failed");
}

var specialty = new Specialty
{
    Name = "Cardiology",
    Description = "Heart Specialist"
};

var doctor = new Doctor
{
    FullName = "Dr Ahmed",
    NationalId = "11111111111122",
    DateOfBirth = new DateTime(1980, 1, 1),
    Gender = Gender.Male,
    LicenseNumber = "DOC123",
    HireDate = DateTime.Now,
    HourRate = 500,
    Specialty = specialty
};

var patient = new Patient
{
    FullName = "Ali Hassan",
    NationalId = "22222222222233",
    DateOfBirth = new DateTime(1995, 5, 5),
    Gender = Gender.Male,
    BloodType = BloodType.OPositive,
    Allergies = new AllergyInfo
    {
        HasDrugAllergy = true,
        AllergyNotes = "Penicillin"
    },
    ChronicConditions = new ChronicConditionInfo
    {
        HasDiabetes = false,
        HasHypertension = true
    }
};

db.AddRange(doctor, patient);
db.SaveChanges();

Console.WriteLine("Data Inserted");

var schedule = new DoctorSchedule
{
    DoctorId = doctor.Id,
    StartTime = DateTime.Now.AddHours(2),
    EndTime = DateTime.Now.AddHours(3),
    IsBooked = false
};

db.DoctorSchedules.Add(schedule);
db.SaveChanges();

Console.WriteLine("Schedule Added");


var appointment = new Appointment
{
    PatientId = patient.Id,
    ScheduleId = schedule.Id,
    Status = AppointmentStatus.Confirmed
};

schedule.IsBooked = true;

db.Appointments.Add(appointment);
db.SaveChanges();

Console.WriteLine("Appointment Booked");



var medication = new Medication
{
    Name = "Aspirin",
    GenericName = "Acetylsalicylic Acid"
};

db.Medications.Add(medication);
db.SaveChanges();

var prescription = new Prescription
{
    AppointmentId = appointment.Id,
    MedicationId = medication.Id,
    Dosage = "500mg",
    Frequency = "Twice Daily"
};

db.Prescriptions.Add(prescription);
db.SaveChanges();

Console.WriteLine("Prescription Added");

patient.IsDeleted = true;
db.SaveChanges();

Console.WriteLine("Soft Delete Done");

var patients = db.Patients.ToList();

Console.WriteLine($"Patients Count = {patients.Count}");

var doctors = db.Doctors
    .AsNoTracking()
    .ToList();

Console.WriteLine($"Doctors = {doctors.Count}");

using var db1 = new AppDbContext(options);
using var db2 = new AppDbContext(options);

var sched1 = db1.DoctorSchedules.First();
var sched2 = db2.DoctorSchedules.First();

sched1.IsBooked = true;
db1.SaveChanges();

sched2.IsBooked = true;

try
{
    db2.SaveChanges();
}
catch (DbUpdateConcurrencyException)
{
    Console.WriteLine("Concurrency Conflict Detected");
}


using var transaction = db.Database.BeginTransaction();

var appt = db.Appointments
    .Include(a => a.Schedule)
    .First();

appt.Status = AppointmentStatus.Cancelled;
appt.Schedule.IsBooked = false;

db.SaveChanges();

transaction.Commit();

Console.WriteLine("Appointment Cancelled and Slot Released");