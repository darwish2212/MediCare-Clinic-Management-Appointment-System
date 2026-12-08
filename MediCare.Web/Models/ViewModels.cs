using System.ComponentModel.DataAnnotations;
using MediCare.Core.DTOs;
using MediCare.Core.Entities;
using MediCare.Core.Enums;

namespace MediCare.Web.Models;

public class LoginViewModel
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    public bool RememberMe { get; set; }
    public string? ReturnUrl { get; set; }
}

public class RegisterPatientViewModel
{
    [Required, StringLength(100)]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, Phone]
    [Display(Name = "Phone Number")]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required, StringLength(100, MinimumLength = 6)]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [DataType(DataType.Password)]
    [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
    public string ConfirmPassword { get; set; } = string.Empty;

    [Display(Name = "Preferred Clinic / Hospital")]
    public int? TenantId { get; set; }

    [Display(Name = "Blood Group")]
    public string? BloodGroup { get; set; }

    [Display(Name = "Emergency Contact")]
    public string? EmergencyContact { get; set; }

    [Display(Name = "Known Allergies")]
    public string? Allergies { get; set; }
}

public class RegisterClinicViewModel
{
    [Required, StringLength(150)]
    [Display(Name = "Clinic / Organization Name")]
    public string ClinicName { get; set; } = string.Empty;

    [Required, StringLength(50)]
    [RegularExpression("^[a-z0-9-]+$", ErrorMessage = "Subdomain slug can only contain lowercase letters, numbers, and hyphens.")]
    [Display(Name = "Clinic Subdomain / Slug (e.g. 'cairo-cure')")]
    public string Slug { get; set; } = string.Empty;

    [Required, EmailAddress]
    [Display(Name = "Official Clinic Email")]
    public string ClinicEmail { get; set; } = string.Empty;

    [Required, Phone]
    [Display(Name = "Clinic Phone Number")]
    public string ClinicPhone { get; set; } = string.Empty;

    [Display(Name = "Address & City")]
    public string? ClinicAddress { get; set; }

    [Required]
    [Display(Name = "Subscription Plan")]
    public string SubscriptionPlan { get; set; } = "Professional";

    [Required, StringLength(100)]
    [Display(Name = "Administrator Full Name")]
    public string AdminFullName { get; set; } = string.Empty;

    [Required, EmailAddress]
    [Display(Name = "Administrator Email")]
    public string AdminEmail { get; set; } = string.Empty;

    [Required, StringLength(100, MinimumLength = 6)]
    [DataType(DataType.Password)]
    public string AdminPassword { get; set; } = string.Empty;
}

public class BookAppointmentViewModel
{
    [Required]
    public int DoctorId { get; set; }

    public int? TenantId { get; set; }
    public int? SpecializationId { get; set; }

    [Required]
    [DataType(DataType.Date)]
    public DateTime AppointmentDate { get; set; } = DateTime.Today.AddDays(1);

    [Required]
    public string SelectedTimeSlot { get; set; } = string.Empty;

    public string? Notes { get; set; }

    // Display helpers
    public Doctor? Doctor { get; set; }
    public List<Specialization> Specializations { get; set; } = new();
    public List<Doctor> AvailableDoctors { get; set; } = new();
    public List<Tenant> ActiveClinics { get; set; } = new();
}

public class ConsultationViewModel
{
    public int AppointmentId { get; set; }
    public int DoctorId { get; set; }
    public int PatientId { get; set; }

    public string DoctorName { get; set; } = string.Empty;
    public string PatientName { get; set; } = string.Empty;
    public string? PatientBloodGroup { get; set; }
    public string? PatientEmergencyContact { get; set; }
    public string? PatientAllergies { get; set; }
    public DateTime AppointmentDateTime { get; set; }

    [Required]
    public string Symptoms { get; set; } = string.Empty;

    [Required]
    public string Diagnosis { get; set; } = string.Empty;

    public string TreatmentNotes { get; set; } = string.Empty;
    public string Instructions { get; set; } = string.Empty;

    public List<PrescriptionItemInputModel> Medicines { get; set; } = new();
}

public class PrescriptionItemInputModel
{
    public string MedicineName { get; set; } = string.Empty;
    public string Dosage { get; set; } = string.Empty;
    public string Frequency { get; set; } = string.Empty;
    public int DurationDays { get; set; } = 7;
}
