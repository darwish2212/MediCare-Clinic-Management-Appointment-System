using MediCare.Core.Interfaces;

namespace MediCare.Core.Entities;

public class MedicalRecord : ITenantEntity
{
    public int Id { get; set; }
    public int AppointmentId { get; set; }
    public int DoctorId { get; set; }
    public int PatientId { get; set; }
    public string Symptoms { get; set; } = string.Empty;
    public string Diagnosis { get; set; } = string.Empty;
    public string TreatmentNotes { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // SaaS Multi-Tenancy
    public int? TenantId { get; set; }
    public virtual Tenant? Tenant { get; set; }

    // Navigation properties
    public virtual Appointment? Appointment { get; set; }
    public virtual Doctor? Doctor { get; set; }
    public virtual Patient? Patient { get; set; }
    public virtual Prescription? Prescription { get; set; }
    public virtual ICollection<RecordAttachment> Attachments { get; set; } = new List<RecordAttachment>();
}

