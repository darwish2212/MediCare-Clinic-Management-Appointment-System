using MediCare.Core.Entities;

namespace MediCare.Core.Interfaces.Repositories;

public interface IMedicalRecordRepository : IGenericRepository<MedicalRecord>
{
    Task<MedicalRecord?> GetRecordWithDetailsAsync(int id);
    Task<MedicalRecord?> GetByAppointmentIdAsync(int appointmentId);
    Task<IEnumerable<MedicalRecord>> GetRecordsByPatientIdAsync(int patientId);
    Task<IEnumerable<MedicalRecord>> GetRecordsByDoctorIdAsync(int doctorId);
}
