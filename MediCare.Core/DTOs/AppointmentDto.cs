using MediCare.Core.Enums;

namespace MediCare.Core.DTOs;

public class AppointmentDto
{
    public int Id { get; set; }
    public int DoctorId { get; set; }
    public string DoctorName { get; set; } = string.Empty;
    public string SpecializationName { get; set; } = string.Empty;
    public int PatientId { get; set; }
    public string PatientName { get; set; } = string.Empty;
    public string PatientEmail { get; set; } = string.Empty;
    public string PatientPhone { get; set; } = string.Empty;
    public DateTime AppointmentDateTime { get; set; }
    public AppointmentStatus Status { get; set; }
    public string? Notes { get; set; }
    public decimal Fee { get; set; }
    public bool HasMedicalRecord { get; set; }
    public int? MedicalRecordId { get; set; }
}

public class BookAppointmentDto
{
    public int DoctorId { get; set; }
    public int PatientId { get; set; }
    public DateTime AppointmentDateTime { get; set; }
    public string? Notes { get; set; }
    public decimal Fee { get; set; }
}

public class AppointmentCalendarEventDto
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Start { get; set; } = string.Empty;
    public string End { get; set; } = string.Empty;
    public string Color { get; set; } = "#0d6efd";
    public string TextColor { get; set; } = "#ffffff";
    public string Status { get; set; } = string.Empty;
    public string PatientName { get; set; } = string.Empty;
    public string DoctorName { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
}
