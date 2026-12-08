using MediCare.Core.DTOs;
using MediCare.Core.Entities;

namespace MediCare.Core.Interfaces.Services;

public interface IMedicalRecordService
{
    Task<MedicalRecordDto?> GetRecordByIdAsync(int id);
    Task<MedicalRecordDto?> GetRecordByAppointmentIdAsync(int appointmentId);
    Task<IEnumerable<MedicalRecordDto>> GetRecordsByPatientIdAsync(int patientId);
    Task<IEnumerable<MedicalRecordDto>> GetRecordsByDoctorIdAsync(int doctorId);
    Task<MedicalRecordDto> CreateRecordAsync(CreateMedicalRecordDto dto);
    Task<AttachmentDto> AddAttachmentAsync(int medicalRecordId, string fileName, string filePath, string fileType, long fileSizeBytes);
    Task<bool> DeleteAttachmentAsync(int attachmentId);
}
