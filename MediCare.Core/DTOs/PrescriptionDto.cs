namespace MediCare.Core.DTOs;

public class PrescriptionDto
{
    public int Id { get; set; }
    public int MedicalRecordId { get; set; }
    public int DoctorId { get; set; }
    public string DoctorName { get; set; } = string.Empty;
    public string DoctorSpecialization { get; set; } = string.Empty;
    public int PatientId { get; set; }
    public string PatientName { get; set; } = string.Empty;
    public string? PatientBloodGroup { get; set; }
    public string? PatientEmergencyContact { get; set; }
    public DateTime PrescriptionDate { get; set; }
    public string Instructions { get; set; } = string.Empty;
    public List<PrescriptionItemDto> Items { get; set; } = new();
}

public class PrescriptionItemDto
{
    public int Id { get; set; }
    public string MedicineName { get; set; } = string.Empty;
    public string Dosage { get; set; } = string.Empty;
    public string Frequency { get; set; } = string.Empty;
    public int DurationDays { get; set; }
}

public class CreatePrescriptionDto
{
    public int MedicalRecordId { get; set; }
    public int DoctorId { get; set; }
    public int PatientId { get; set; }
    public string Instructions { get; set; } = string.Empty;
    public List<PrescriptionItemDto> Items { get; set; } = new();
}
