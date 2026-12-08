using MediCare.Core.DTOs;
using MediCare.Core.Entities;
using MediCare.Core.Interfaces;
using MediCare.Core.Interfaces.Services;

namespace MediCare.Services;

public class DoctorScheduleService : IDoctorScheduleService
{
    private readonly IUnitOfWork _unitOfWork;

    public DoctorScheduleService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<DoctorScheduleDto>> GetDoctorSchedulesAsync(int doctorId)
    {
        var schedules = await _unitOfWork.DoctorSchedules.GetSchedulesByDoctorIdAsync(doctorId);

        return schedules.Select(s => new DoctorScheduleDto
        {
            Id = s.Id,
            DoctorId = s.DoctorId,
            DayOfWeek = s.DayOfWeek,
            StartTime = s.StartTime,
            EndTime = s.EndTime,
            SlotDurationMinutes = s.SlotDurationMinutes,
            IsActive = s.IsActive
        });
    }

    public async Task<IEnumerable<AvailableSlotDto>> GetAvailableSlotsAsync(int doctorId, DateTime targetDate)
    {
        var schedule = await _unitOfWork.DoctorSchedules.GetScheduleForDayAsync(doctorId, targetDate.DayOfWeek);
        if (schedule == null || !schedule.IsActive)
        {
            return Enumerable.Empty<AvailableSlotDto>();
        }

        var appointments = await _unitOfWork.Appointments.GetDoctorAppointmentsAsync(doctorId, targetDate);
        var activeAppointments = appointments
            .Where(a => a.Status != Core.Enums.AppointmentStatus.Cancelled && a.Status != Core.Enums.AppointmentStatus.NoShow)
            .ToList();

        var slots = new List<AvailableSlotDto>();
        var currentSlotTime = targetDate.Date.Add(schedule.StartTime);
        var dayEndTime = targetDate.Date.Add(schedule.EndTime);
        var duration = schedule.SlotDurationMinutes > 0 ? schedule.SlotDurationMinutes : 30;

        while (currentSlotTime.AddMinutes(duration) <= dayEndTime)
        {
            var slotEnd = currentSlotTime.AddMinutes(duration);

            // Cannot book slots in the past
            var isPast = currentSlotTime < DateTime.UtcNow;

            // Check if slot conflicts with any existing appointment
            var hasConflict = activeAppointments.Any(a =>
                a.AppointmentDateTime < slotEnd &&
                a.AppointmentDateTime.AddMinutes(duration) > currentSlotTime);

            slots.Add(new AvailableSlotDto
            {
                SlotDateTime = currentSlotTime,
                FormattedTime = currentSlotTime.ToString("hh:mm tt"),
                IsAvailable = !isPast && !hasConflict,
                Reason = isPast ? "Slot has passed" : (hasConflict ? "Already booked" : null)
            });

            currentSlotTime = currentSlotTime.AddMinutes(duration);
        }

        return slots;
    }

    public async Task<DoctorScheduleDto> AddOrUpdateScheduleAsync(DoctorSchedule schedule)
    {
        var existing = await _unitOfWork.DoctorSchedules.GetScheduleForDayAsync(schedule.DoctorId, schedule.DayOfWeek);
        if (existing != null)
        {
            existing.StartTime = schedule.StartTime;
            existing.EndTime = schedule.EndTime;
            existing.SlotDurationMinutes = schedule.SlotDurationMinutes;
            existing.IsActive = schedule.IsActive;
            _unitOfWork.DoctorSchedules.Update(existing);
        }
        else
        {
            await _unitOfWork.DoctorSchedules.AddAsync(schedule);
        }

        await _unitOfWork.CompleteAsync();

        var saved = existing ?? schedule;
        return new DoctorScheduleDto
        {
            Id = saved.Id,
            DoctorId = saved.DoctorId,
            DayOfWeek = saved.DayOfWeek,
            StartTime = saved.StartTime,
            EndTime = saved.EndTime,
            SlotDurationMinutes = saved.SlotDurationMinutes,
            IsActive = saved.IsActive
        };
    }

    public async Task<bool> DeleteScheduleAsync(int scheduleId)
    {
        var schedule = await _unitOfWork.DoctorSchedules.GetByIdAsync(scheduleId);
        if (schedule == null) return false;

        _unitOfWork.DoctorSchedules.Remove(schedule);
        await _unitOfWork.CompleteAsync();
        return true;
    }

    public async Task<bool> CheckSlotAvailabilityAsync(int doctorId, DateTime requestedDateTime, int slotDurationMinutes = 30)
    {
        if (requestedDateTime < DateTime.UtcNow) return false;

        var schedule = await _unitOfWork.DoctorSchedules.GetScheduleForDayAsync(doctorId, requestedDateTime.DayOfWeek);
        if (schedule == null || !schedule.IsActive) return false;

        var timeOfDay = requestedDateTime.TimeOfDay;
        if (timeOfDay < schedule.StartTime || timeOfDay.Add(TimeSpan.FromMinutes(slotDurationMinutes)) > schedule.EndTime)
        {
            return false;
        }

        var hasConflict = await _unitOfWork.Appointments.HasConflictAsync(doctorId, requestedDateTime, slotDurationMinutes);
        return !hasConflict;
    }
}
