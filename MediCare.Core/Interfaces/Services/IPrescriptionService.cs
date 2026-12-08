using MediCare.Core.DTOs;

namespace MediCare.Core.Interfaces.Services;

public interface IPrescriptionService
{
    Task<PrescriptionDto?> GetPrescriptionByIdAsync(int id);
    Task<PrescriptionDto?> GetPrescriptionByRecordIdAsync(int medicalRecordId);
    Task<IEnumerable<PrescriptionDto>> GetPrescriptionsByPatientIdAsync(int patientId);
    Task<IEnumerable<PrescriptionDto>> GetPrescriptionsByDoctorIdAsync(int doctorId);
    Task<PrescriptionDto> CreatePrescriptionAsync(CreatePrescriptionDto dto);
}
