using Microsoft.EntityFrameworkCore;

namespace MedCoreSmartHospitalSystem.Data
{
    public static class CompiledQueries
    {
        public static readonly Func<AppDbContext, int, object?> GetDoctorDashboardSummary =
            EF.CompileQuery((AppDbContext db, int doctorId) =>
                db.DoctorSchedules
                    .AsNoTracking()
                    .Where(s => s.DoctorId == doctorId)
                    .Select(s => new
                    {
                        DoctorId = doctorId,
                        TotalSlots = db.DoctorSchedules.Count(x => x.DoctorId == doctorId),
                        BookedSlots = db.DoctorSchedules.Count(x => x.DoctorId == doctorId && x.IsBooked),
                        FreeSlots = db.DoctorSchedules.Count(x => x.DoctorId == doctorId && !x.IsBooked)
                    })
                    .FirstOrDefault());

        public static readonly Func<AppDbContext, int, DateTime?, DateTime?, object?> GetNextAvailableSchedule =
            EF.CompileQuery((AppDbContext db, int doctorId, DateTime? from, DateTime? to) =>
                db.DoctorSchedules
                    .AsNoTracking()
                    .Where(s =>
                        s.DoctorId == doctorId &&
                        !s.IsBooked &&
                        (!from.HasValue || s.StartTime >= from.Value) &&
                        (!to.HasValue || s.EndTime <= to.Value))
                    .OrderBy(s => s.StartTime)
                    .Select(s => new
                    {
                        s.Id,
                        s.StartTime,
                        s.EndTime
                    })
                    .FirstOrDefault());
    }
}