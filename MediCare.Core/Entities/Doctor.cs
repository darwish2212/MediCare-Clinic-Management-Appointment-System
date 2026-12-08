using System.ComponentModel.DataAnnotations.Schema;
using MediCare.Core.Interfaces;

namespace MediCare.Core.Entities;

public class Doctor : ITenantEntity
{
    public int Id { get; set; }
    public string ApplicationUserId { get; set; } = string.Empty;
    public int SpecializationId { get; set; }
    
    [Column(TypeName = "decimal(18,2)")]
    public decimal ConsultationFee { get; set; }
    
    public string Bio { get; set; } = string.Empty;
    public bool IsApproved { get; set; } = false;
    public int ExperienceYears { get; set; }

    // SaaS Multi-Tenancy
    public int? TenantId { get; set; }
    public virtual Tenant? Tenant { get; set; }

    // Navigation properties
    public virtual ApplicationUser? ApplicationUser { get; set; }
    public virtual Specialization? Specialization { get; set; }
    public virtual ICollection<DoctorSchedule> Schedules { get; set; } = new List<DoctorSchedule>();
    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    public virtual ICollection<MedicalRecord> MedicalRecords { get; set; } = new List<MedicalRecord>();
    public virtual ICollection<Prescription> Prescriptions { get; set; } = new List<Prescription>();
}

