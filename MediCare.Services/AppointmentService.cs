using MediCare.Core.DTOs;
using MediCare.Core.Entities;
using MediCare.Core.Enums;
using MediCare.Core.Interfaces;
using MediCare.Core.Interfaces.Services;

namespace MediCare.Services;

public class AppointmentService : IAppointmentService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDoctorScheduleService _scheduleService;
    private readonly INotificationService _notificationService;

    public AppointmentService(
        IUnitOfWork _unitOfWork,
        IDoctorScheduleService scheduleService,
        INotificationService notificationService)
    {
        this._unitOfWork = _unitOfWork;
        _scheduleService = scheduleService;
        _notificationService = notificationService;
    }

    public async Task<AppointmentDto?> GetAppointmentByIdAsync(int id)
    {
        var apt = await _unitOfWork.Appointments.GetAppointmentWithDetailsAsync(id);
        return apt == null ? null : MapToDto(apt);
    }

    public async Task<IEnumerable<AppointmentDto>> GetDoctorAppointmentsAsync(int doctorId, DateTime? date = null)
    {
        var appointments = await _unitOfWork.Appointments.GetDoctorAppointmentsAsync(doctorId, date);
        return appointments.Select(MapToDto);
    }

    public async Task<IEnumerable<AppointmentDto>> GetPatientAppointmentsAsync(int patientId)
    {
        var appointments = await _unitOfWork.Appointments.GetPatientAppointmentsAsync(patientId);
        return appointments.Select(MapToDto);
    }

    public async Task<IEnumerable<AppointmentDto>> GetAllAppointmentsAsync()
    {
        var appointments = await _unitOfWork.Appointments.GetRecentAppointmentsAsync(500);
        return appointments.Select(MapToDto);
    }

    public async Task<IEnumerable<AppointmentCalendarEventDto>> GetCalendarEventsForDoctorAsync(int doctorId, DateTime start, DateTime end)
    {
        var appointments = await _unitOfWork.Appointments.GetAppointmentsByDateRangeAsync(start, end);
        var doctorAppointments = appointments.Where(a => a.DoctorId == doctorId);

        return doctorAppointments.Select(a => new AppointmentCalendarEventDto
        {
            Id = a.Id.ToString(),
            Title = $"Patient: {a.Patient?.ApplicationUser?.FullName ?? "Patient"}",
            Start = a.AppointmentDateTime.ToString("s"),
            End = a.AppointmentDateTime.AddMinutes(30).ToString("s"),
            Color = GetStatusColor(a.Status),
            Status = a.Status.ToString(),
            PatientName = a.Patient?.ApplicationUser?.FullName ?? string.Empty,
            DoctorName = a.Doctor?.ApplicationUser?.FullName ?? string.Empty,
            Url = $"/Doctor/Consultation/{a.Id}"
        });
    }

    public async Task<IEnumerable<AppointmentCalendarEventDto>> GetCalendarEventsForPatientAsync(int patientId, DateTime start, DateTime end)
    {
        var appointments = await _unitOfWork.Appointments.GetAppointmentsByDateRangeAsync(start, end);
        var patientAppointments = appointments.Where(a => a.PatientId == patientId);

        return patientAppointments.Select(a => new AppointmentCalendarEventDto
        {
            Id = a.Id.ToString(),
            Title = $"Dr. {a.Doctor?.ApplicationUser?.FullName ?? "Doctor"} ({a.Doctor?.Specialization?.Name})",
            Start = a.AppointmentDateTime.ToString("s"),
            End = a.AppointmentDateTime.AddMinutes(30).ToString("s"),
            Color = GetStatusColor(a.Status),
            Status = a.Status.ToString(),
            PatientName = a.Patient?.ApplicationUser?.FullName ?? string.Empty,
            DoctorName = a.Doctor?.ApplicationUser?.FullName ?? string.Empty,
            Url = $"/Patient/MyAppointments"
        });
    }

    public async Task<AppointmentDto> BookAppointmentAsync(BookAppointmentDto dto)
    {
        var isAvailable = await _scheduleService.CheckSlotAvailabilityAsync(dto.DoctorId, dto.AppointmentDateTime);
        if (!isAvailable)
        {
            throw new InvalidOperationException("The requested appointment slot is not available or has already been booked.");
        }

        var doctor = await _unitOfWork.Doctors.GetByIdAsync(dto.DoctorId);
        if (doctor == null)
        {
            throw new InvalidOperationException("Doctor not found.");
        }

        var appointment = new Appointment
        {
            DoctorId = dto.DoctorId,
            PatientId = dto.PatientId,
            AppointmentDateTime = dto.AppointmentDateTime,
            Status = AppointmentStatus.Pending,
            Notes = dto.Notes,
            Fee = dto.Fee > 0 ? dto.Fee : doctor.ConsultationFee,
            TenantId = doctor.TenantId,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.Appointments.AddAsync(appointment);
        await _unitOfWork.CompleteAsync();

        var created = await _unitOfWork.Appointments.GetAppointmentWithDetailsAsync(appointment.Id);
        var createdDto = MapToDto(created!);

        // Send confirmation notification
        try
        {
            await _notificationService.SendAppointmentConfirmationAsync(createdDto);
        }
        catch
        {
            // Logging can happen here, don't fail transaction on notification error
        }

        return createdDto;
    }

    public async Task<bool> UpdateStatusAsync(int appointmentId, AppointmentStatus newStatus)
    {
        var apt = await _unitOfWork.Appointments.GetByIdAsync(appointmentId);
        if (apt == null) return false;

        apt.Status = newStatus;
        _unitOfWork.Appointments.Update(apt);
        await _unitOfWork.CompleteAsync();
        return true;
    }

    public async Task<bool> CancelAppointmentAsync(int appointmentId, string? reason = null)
    {
        var apt = await _unitOfWork.Appointments.GetAppointmentWithDetailsAsync(appointmentId);
        if (apt == null) return false;

        apt.Status = AppointmentStatus.Cancelled;
        _unitOfWork.Appointments.Update(apt);
        await _unitOfWork.CompleteAsync();

        try
        {
            await _notificationService.SendAppointmentCancellationAsync(MapToDto(apt), reason);
        }
        catch
        {
            // Non-critical notification failure
        }

        return true;
    }

    private static AppointmentDto MapToDto(Appointment a)
    {
        return new AppointmentDto
        {
            Id = a.Id,
            DoctorId = a.DoctorId,
            DoctorName = a.Doctor?.ApplicationUser?.FullName ?? "Unknown Doctor",
            SpecializationName = a.Doctor?.Specialization?.Name ?? "General",
            PatientId = a.PatientId,
            PatientName = a.Patient?.ApplicationUser?.FullName ?? "Unknown Patient",
            PatientEmail = a.Patient?.ApplicationUser?.Email ?? string.Empty,
            PatientPhone = a.Patient?.ApplicationUser?.PhoneNumber ?? string.Empty,
            AppointmentDateTime = a.AppointmentDateTime,
            Status = a.Status,
            Notes = a.Notes,
            Fee = a.Fee,
            HasMedicalRecord = a.MedicalRecord != null,
            MedicalRecordId = a.MedicalRecord?.Id
        };
    }

    private static string GetStatusColor(AppointmentStatus status) => status switch
    {
        AppointmentStatus.Pending => "#f59e0b",   // Amber
        AppointmentStatus.Confirmed => "#0284c7", // Sky Blue
        AppointmentStatus.Completed => "#10b981", // Emerald Green
        AppointmentStatus.Cancelled => "#ef4444", // Red
        AppointmentStatus.NoShow => "#6b7280",    // Gray
        _ => "#3b82f6"
    };
}
