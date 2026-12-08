using MediCare.Core.Entities;

namespace MediCare.Core.Interfaces.Repositories;

public interface IPrescriptionRepository : IGenericRepository<Prescription>
{
    Task<Prescription?> GetPrescriptionWithDetailsAsync(int id);
    Task<Prescription?> GetByMedicalRecordIdAsync(int medicalRecordId);
    Task<IEnumerable<Prescription>> GetPrescriptionsByPatientIdAsync(int patientId);
    Task<IEnumerable<Prescription>> GetPrescriptionsByDoctorIdAsync(int doctorId);
}
