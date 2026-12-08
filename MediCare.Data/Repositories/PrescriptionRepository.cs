using MediCare.Core.Entities;
using MediCare.Core.Interfaces.Repositories;
using MediCare.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace MediCare.Data.Repositories;

public class PrescriptionRepository : GenericRepository<Prescription>, IPrescriptionRepository
{
    public PrescriptionRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Prescription?> GetPrescriptionWithDetailsAsync(int id)
    {
        return await _dbSet
            .Include(p => p.Doctor)
                .ThenInclude(d => d!.ApplicationUser)
            .Include(p => p.Doctor)
                .ThenInclude(d => d!.Specialization)
            .Include(p => p.Patient)
                .ThenInclude(pt => pt!.ApplicationUser)
            .Include(p => p.Items)
            .Include(p => p.MedicalRecord)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<Prescription?> GetByMedicalRecordIdAsync(int medicalRecordId)
    {
        return await _dbSet
            .Include(p => p.Doctor)
                .ThenInclude(d => d!.ApplicationUser)
            .Include(p => p.Doctor)
                .ThenInclude(d => d!.Specialization)
            .Include(p => p.Patient)
                .ThenInclude(pt => pt!.ApplicationUser)
            .Include(p => p.Items)
            .FirstOrDefaultAsync(p => p.MedicalRecordId == medicalRecordId);
    }

    public async Task<IEnumerable<Prescription>> GetPrescriptionsByPatientIdAsync(int patientId)
    {
        return await _dbSet
            .Include(p => p.Doctor)
                .ThenInclude(d => d!.ApplicationUser)
            .Include(p => p.Doctor)
                .ThenInclude(d => d!.Specialization)
            .Include(p => p.Items)
            .Where(p => p.PatientId == patientId)
            .OrderByDescending(p => p.PrescriptionDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<Prescription>> GetPrescriptionsByDoctorIdAsync(int doctorId)
    {
        return await _dbSet
            .Include(p => p.Patient)
                .ThenInclude(pt => pt!.ApplicationUser)
            .Include(p => p.Items)
            .Where(p => p.DoctorId == doctorId)
            .OrderByDescending(p => p.PrescriptionDate)
            .ToListAsync();
    }
}
