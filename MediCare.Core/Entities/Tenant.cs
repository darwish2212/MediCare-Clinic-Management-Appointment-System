namespace MediCare.Core.Entities;

public class Tenant
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string? LogoUrl { get; set; }
    public string SubscriptionPlan { get; set; } = "Starter"; // Starter, Professional, Enterprise
    public string SubscriptionStatus { get; set; } = "Active"; // Active, Trialing, Expired, Suspended
    public DateTime? SubscriptionExpiresAt { get; set; }
    public int MaxDoctors { get; set; } = 5;
    public int MaxAppointmentsPerMonth { get; set; } = 200;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public virtual ICollection<ApplicationUser> Users { get; set; } = new List<ApplicationUser>();
    public virtual ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();
    public virtual ICollection<Patient> Patients { get; set; } = new List<Patient>();
    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    public virtual ICollection<MedicalRecord> MedicalRecords { get; set; } = new List<MedicalRecord>();
    public virtual ICollection<DoctorSchedule> DoctorSchedules { get; set; } = new List<DoctorSchedule>();
    public virtual ICollection<Prescription> Prescriptions { get; set; } = new List<Prescription>();
}
