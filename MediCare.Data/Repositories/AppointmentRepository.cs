using MediCare.Core.Entities;
using MediCare.Core.Enums;
using MediCare.Core.Interfaces.Repositories;
using MediCare.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace MediCare.Data.Repositories;

public class AppointmentRepository : GenericRepository<Appointment>, IAppointmentRepository
{
    public AppointmentRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Appointment>> GetDoctorAppointmentsAsync(int doctorId, DateTime? date = null)
    {
        var query = _dbSet
            .Include(a => a.Patient)
                .ThenInclude(p => p!.ApplicationUser)
            .Include(a => a.MedicalRecord)
            .Where(a => a.DoctorId == doctorId);

        if (date.HasValue)
        {
            var targetDate = date.Value.Date;
            query = query.Where(a => a.AppointmentDateTime.Date == targetDate);
        }

        return await query.OrderBy(a => a.AppointmentDateTime).ToListAsync();
    }

    public async Task<IEnumerable<Appointment>> GetPatientAppointmentsAsync(int patientId)
    {
        return await _dbSet
            .Include(a => a.Doctor)
                .ThenInclude(d => d!.ApplicationUser)
            .Include(a => a.Doctor)
                .ThenInclude(d => d!.Specialization)
            .Include(a => a.MedicalRecord)
            .Where(a => a.PatientId == patientId)
            .OrderByDescending(a => a.AppointmentDateTime)
            .ToListAsync();
    }

    public async Task<bool> HasConflictAsync(int doctorId, DateTime appointmentDateTime, int slotDurationMinutes = 30, int? excludeAppointmentId = null)
    {
        var slotEnd = appointmentDateTime.AddMinutes(slotDurationMinutes);

        var query = _dbSet.Where(a => a.DoctorId == doctorId &&
                                      a.Status != AppointmentStatus.Cancelled &&
                                      a.Status != AppointmentStatus.NoShow);

        if (excludeAppointmentId.HasValue)
        {
            query = query.Where(a => a.Id != excludeAppointmentId.Value);
        }

        // An appointment conflicts if it starts before this slot ends and ends after this slot starts
        return await query.AnyAsync(a => a.AppointmentDateTime < slotEnd &&
                                         a.AppointmentDateTime.AddMinutes(slotDurationMinutes) > appointmentDateTime);
    }

    public async Task<Appointment?> GetAppointmentWithDetailsAsync(int id)
    {
        return await _dbSet
            .Include(a => a.Doctor)
                .ThenInclude(d => d!.ApplicationUser)
            .Include(a => a.Doctor)
                .ThenInclude(d => d!.Specialization)
            .Include(a => a.Patient)
                .ThenInclude(p => p!.ApplicationUser)
            .Include(a => a.MedicalRecord)
                .ThenInclude(m => m!.Prescription)
                    .ThenInclude(p => p!.Items)
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task<IEnumerable<Appointment>> GetRecentAppointmentsAsync(int count)
    {
        return await _dbSet
            .Include(a => a.Doctor)
                .ThenInclude(d => d!.ApplicationUser)
            .Include(a => a.Doctor)
                .ThenInclude(d => d!.Specialization)
            .Include(a => a.Patient)
                .ThenInclude(p => p!.ApplicationUser)
            .OrderByDescending(a => a.CreatedAt)
            .Take(count)
            .ToListAsync();
    }

    public async Task<IEnumerable<Appointment>> GetAppointmentsByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        return await _dbSet
            .Include(a => a.Doctor)
                .ThenInclude(d => d!.ApplicationUser)
            .Include(a => a.Doctor)
                .ThenInclude(d => d!.Specialization)
            .Include(a => a.Patient)
                .ThenInclude(p => p!.ApplicationUser)
            .Where(a => a.AppointmentDateTime >= startDate && a.AppointmentDateTime <= endDate)
            .OrderBy(a => a.AppointmentDateTime)
            .ToListAsync();
    }
}
