using MediCare.Core.Interfaces;

namespace MediCare.Core.Entities;

public class Patient : ITenantEntity
{
    public int Id { get; set; }
    public string ApplicationUserId { get; set; } = string.Empty;
    public string? BloodGroup { get; set; }
    public string? EmergencyContact { get; set; }
    public string? Allergies { get; set; }
    public string? MedicalHistory { get; set; }

    // SaaS Multi-Tenancy
    public int? TenantId { get; set; }
    public virtual Tenant? Tenant { get; set; }

    // Navigation properties
    public virtual ApplicationUser? ApplicationUser { get; set; }
    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    public virtual ICollection<MedicalRecord> MedicalRecords { get; set; } = new List<MedicalRecord>();
    public virtual ICollection<Prescription> Prescriptions { get; set; } = new List<Prescription>();
}

