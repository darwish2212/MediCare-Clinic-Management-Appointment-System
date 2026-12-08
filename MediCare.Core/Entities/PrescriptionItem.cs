namespace MediCare.Core.Entities;

public class PrescriptionItem
{
    public int Id { get; set; }
    public int PrescriptionId { get; set; }
    public string MedicineName { get; set; } = string.Empty;
    public string Dosage { get; set; } = string.Empty; // e.g. "500mg"
    public string Frequency { get; set; } = string.Empty; // e.g. "1-0-1 After Meals"
    public int DurationDays { get; set; } // e.g. 7

    // Navigation property
    public virtual Prescription? Prescription { get; set; }
}
