using MediCare.Core.DTOs;
using MediCare.Core.Entities;

namespace MediCare.Core.Interfaces.Services;

public interface IDoctorScheduleService
{
    Task<IEnumerable<DoctorScheduleDto>> GetDoctorSchedulesAsync(int doctorId);
    Task<IEnumerable<AvailableSlotDto>> GetAvailableSlotsAsync(int doctorId, DateTime targetDate);
    Task<DoctorScheduleDto> AddOrUpdateScheduleAsync(DoctorSchedule schedule);
    Task<bool> DeleteScheduleAsync(int scheduleId);
    Task<bool> CheckSlotAvailabilityAsync(int doctorId, DateTime requestedDateTime, int slotDurationMinutes = 30);
}
