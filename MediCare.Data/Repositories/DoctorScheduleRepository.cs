using MediCare.Core.Entities;
using MediCare.Core.Interfaces.Repositories;
using MediCare.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace MediCare.Data.Repositories;

public class DoctorScheduleRepository : GenericRepository<DoctorSchedule>, IDoctorScheduleRepository
{
    public DoctorScheduleRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<DoctorSchedule>> GetSchedulesByDoctorIdAsync(int doctorId)
    {
        return await _dbSet
            .Where(s => s.DoctorId == doctorId && s.IsActive)
            .OrderBy(s => s.DayOfWeek)
            .ThenBy(s => s.StartTime)
            .ToListAsync();
    }

    public async Task<DoctorSchedule?> GetScheduleForDayAsync(int doctorId, DayOfWeek dayOfWeek)
    {
        return await _dbSet
            .FirstOrDefaultAsync(s => s.DoctorId == doctorId && s.DayOfWeek == dayOfWeek && s.IsActive);
    }

    public async Task<bool> HasOverlappingScheduleAsync(int doctorId, DayOfWeek dayOfWeek, TimeSpan startTime, TimeSpan endTime, int? excludeScheduleId = null)
    {
        var query = _dbSet.Where(s => s.DoctorId == doctorId && s.DayOfWeek == dayOfWeek && s.IsActive);

        if (excludeScheduleId.HasValue)
        {
            query = query.Where(s => s.Id != excludeScheduleId.Value);
        }

        return await query.AnyAsync(s => s.StartTime < endTime && s.EndTime > startTime);
    }
}
