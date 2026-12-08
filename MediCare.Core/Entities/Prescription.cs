using MediCare.Core.Interfaces;

namespace MediCare.Core.Entities;

public class Prescription : ITenantEntity
{
    public int Id { get; set; }
    public int MedicalRecordId { get; set; }
    public int DoctorId { get; set; }
    public int PatientId { get; set; }
    public DateTime PrescriptionDate { get; set; } = DateTime.UtcNow;
    public string Instructions { get; set; } = string.Empty;

    // SaaS Multi-Tenancy
    public int? TenantId { get; set; }
    public virtual Tenant? Tenant { get; set; }

    // Navigation properties
    public virtual MedicalRecord? MedicalRecord { get; set; }
    public virtual Doctor? Doctor { get; set; }
    public virtual Patient? Patient { get; set; }
    public virtual ICollection<PrescriptionItem> Items { get; set; } = new List<PrescriptionItem>();
}

