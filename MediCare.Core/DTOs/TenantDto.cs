namespace MediCare.Core.DTOs;

public class TenantDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string? LogoUrl { get; set; }
    public string SubscriptionPlan { get; set; } = "Starter";
    public string SubscriptionStatus { get; set; } = "Active";
    public DateTime? SubscriptionExpiresAt { get; set; }
    public int MaxDoctors { get; set; }
    public int MaxAppointmentsPerMonth { get; set; }
    public bool IsActive { get; set; }
    public int DoctorsCount { get; set; }
    public int PatientsCount { get; set; }
    public int AppointmentsCount { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateTenantDto
{
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string SubscriptionPlan { get; set; } = "Starter";
    public string AdminFullName { get; set; } = string.Empty;
    public string AdminEmail { get; set; } = string.Empty;
    public string AdminPassword { get; set; } = string.Empty;
}

public class SaaSGlobalStatsDto
{
    public int TotalClinics { get; set; }
    public int ActiveClinics { get; set; }
    public int TotalDoctors { get; set; }
    public int TotalPatients { get; set; }
    public int TotalAppointments { get; set; }
    public decimal EstimatedMonthlyRecurringRevenue { get; set; }
    public List<TenantDto> TopClinics { get; set; } = new();
}
