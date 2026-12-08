namespace MediCare.Core.DTOs;

public class DashboardStatsDto
{
    public int TotalDoctors { get; set; }
    public int TotalPatients { get; set; }
    public int TotalAppointments { get; set; }
    public int PendingAppointments { get; set; }
    public int ConfirmedAppointments { get; set; }
    public int CompletedAppointments { get; set; }
    public decimal TotalRevenue { get; set; }
    public decimal ThisMonthRevenue { get; set; }
    public List<MonthlyAppointmentStatDto> MonthlyAppointments { get; set; } = new();
    public List<SpecializationStatDto> TopSpecializations { get; set; } = new();
    public List<RecentAppointmentStatDto> RecentAppointments { get; set; } = new();
}

public class MonthlyAppointmentStatDto
{
    public string MonthName { get; set; } = string.Empty;
    public int AppointmentCount { get; set; }
    public decimal Revenue { get; set; }
}

public class SpecializationStatDto
{
    public string SpecializationName { get; set; } = string.Empty;
    public int DoctorCount { get; set; }
    public int AppointmentCount { get; set; }
}

public class RecentAppointmentStatDto
{
    public int Id { get; set; }
    public string PatientName { get; set; } = string.Empty;
    public string DoctorName { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;
    public DateTime DateTime { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal Fee { get; set; }
}
