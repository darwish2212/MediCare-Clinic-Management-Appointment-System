using MediCare.Core.DTOs;
using MediCare.Core.Entities;
using MediCare.Core.Enums;

namespace MediCare.Core.Interfaces.Services;

public interface IAppointmentService
{
    Task<AppointmentDto?> GetAppointmentByIdAsync(int id);
    Task<IEnumerable<AppointmentDto>> GetDoctorAppointmentsAsync(int doctorId, DateTime? date = null);
    Task<IEnumerable<AppointmentDto>> GetPatientAppointmentsAsync(int patientId);
    Task<IEnumerable<AppointmentCalendarEventDto>> GetCalendarEventsForDoctorAsync(int doctorId, DateTime start, DateTime end);
    Task<IEnumerable<AppointmentCalendarEventDto>> GetCalendarEventsForPatientAsync(int patientId, DateTime start, DateTime end);
    Task<AppointmentDto> BookAppointmentAsync(BookAppointmentDto dto);
    Task<bool> UpdateStatusAsync(int appointmentId, AppointmentStatus newStatus);
    Task<bool> CancelAppointmentAsync(int appointmentId, string? reason = null);
    Task<IEnumerable<AppointmentDto>> GetAllAppointmentsAsync();
}
