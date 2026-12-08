using MediCare.Core.Entities;

namespace MediCare.Core.Interfaces.Repositories;

public interface IDoctorScheduleRepository : IGenericRepository<DoctorSchedule>
{
    Task<IEnumerable<DoctorSchedule>> GetSchedulesByDoctorIdAsync(int doctorId);
    Task<DoctorSchedule?> GetScheduleForDayAsync(int doctorId, DayOfWeek dayOfWeek);
    Task<bool> HasOverlappingScheduleAsync(int doctorId, DayOfWeek dayOfWeek, TimeSpan startTime, TimeSpan endTime, int? excludeScheduleId = null);
}
