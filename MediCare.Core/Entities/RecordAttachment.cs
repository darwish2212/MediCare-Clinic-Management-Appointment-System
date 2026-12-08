namespace MediCare.Core.Entities;

public class RecordAttachment
{
    public int Id { get; set; }
    public int MedicalRecordId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public string FileType { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

    // Navigation property
    public virtual MedicalRecord? MedicalRecord { get; set; }
}
