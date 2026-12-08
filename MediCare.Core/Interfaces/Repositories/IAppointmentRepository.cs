using MediCare.Core.Entities;

namespace MediCare.Core.Interfaces.Repositories;

public interface IAppointmentRepository : IGenericRepository<Appointment>
{
    Task<IEnumerable<Appointment>> GetDoctorAppointmentsAsync(int doctorId, DateTime? date = null);
    Task<IEnumerable<Appointment>> GetPatientAppointmentsAsync(int patientId);
    Task<bool> HasConflictAsync(int doctorId, DateTime appointmentDateTime, int slotDurationMinutes = 30, int? excludeAppointmentId = null);
    Task<Appointment?> GetAppointmentWithDetailsAsync(int id);
    Task<IEnumerable<Appointment>> GetRecentAppointmentsAsync(int count);
    Task<IEnumerable<Appointment>> GetAppointmentsByDateRangeAsync(DateTime startDate, DateTime endDate);
}
