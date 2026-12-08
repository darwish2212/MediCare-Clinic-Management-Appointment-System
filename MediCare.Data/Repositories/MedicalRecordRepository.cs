using MediCare.Core.Entities;
using MediCare.Core.Interfaces.Repositories;
using MediCare.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace MediCare.Data.Repositories;

public class MedicalRecordRepository : GenericRepository<MedicalRecord>, IMedicalRecordRepository
{
    public MedicalRecordRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<MedicalRecord?> GetRecordWithDetailsAsync(int id)
    {
        return await _dbSet
            .Include(m => m.Doctor)
                .ThenInclude(d => d!.ApplicationUser)
            .Include(m => m.Doctor)
                .ThenInclude(d => d!.Specialization)
            .Include(m => m.Patient)
                .ThenInclude(p => p!.ApplicationUser)
            .Include(m => m.Appointment)
            .Include(m => m.Attachments)
            .Include(m => m.Prescription)
                .ThenInclude(p => p!.Items)
            .FirstOrDefaultAsync(m => m.Id == id);
    }

    public async Task<MedicalRecord?> GetByAppointmentIdAsync(int appointmentId)
    {
        return await _dbSet
            .Include(m => m.Doctor)
                .ThenInclude(d => d!.ApplicationUser)
            .Include(m => m.Patient)
                .ThenInclude(p => p!.ApplicationUser)
            .Include(m => m.Attachments)
            .Include(m => m.Prescription)
                .ThenInclude(p => p!.Items)
            .FirstOrDefaultAsync(m => m.AppointmentId == appointmentId);
    }

    public async Task<IEnumerable<MedicalRecord>> GetRecordsByPatientIdAsync(int patientId)
    {
        return await _dbSet
            .Include(m => m.Doctor)
                .ThenInclude(d => d!.ApplicationUser)
            .Include(m => m.Doctor)
                .ThenInclude(d => d!.Specialization)
            .Include(m => m.Attachments)
            .Include(m => m.Prescription)
                .ThenInclude(p => p!.Items)
            .Where(m => m.PatientId == patientId)
            .OrderByDescending(m => m.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<MedicalRecord>> GetRecordsByDoctorIdAsync(int doctorId)
    {
        return await _dbSet
            .Include(m => m.Patient)
                .ThenInclude(p => p!.ApplicationUser)
            .Include(m => m.Attachments)
            .Include(m => m.Prescription)
            .Where(m => m.DoctorId == doctorId)
            .OrderByDescending(m => m.CreatedAt)
            .ToListAsync();
    }
}
