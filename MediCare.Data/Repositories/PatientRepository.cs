using MediCare.Core.Entities;
using MediCare.Core.Interfaces.Repositories;
using MediCare.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace MediCare.Data.Repositories;

public class PatientRepository : GenericRepository<Patient>, IPatientRepository
{
    public PatientRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Patient?> GetPatientWithDetailsAsync(int id)
    {
        return await _dbSet
            .Include(p => p.ApplicationUser)
            .Include(p => p.Appointments)
            .Include(p => p.MedicalRecords)
            .Include(p => p.Prescriptions)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<Patient?> GetByUserIdAsync(string userId)
    {
        return await _dbSet
            .Include(p => p.ApplicationUser)
            .Include(p => p.Appointments)
            .Include(p => p.MedicalRecords)
            .FirstOrDefaultAsync(p => p.ApplicationUserId == userId);
    }

    public async Task<IEnumerable<Patient>> GetAllWithDetailsAsync()
    {
        return await _dbSet
            .Include(p => p.ApplicationUser)
            .Include(p => p.Appointments)
            .OrderBy(p => p.ApplicationUser!.FullName)
            .ToListAsync();
    }
}
