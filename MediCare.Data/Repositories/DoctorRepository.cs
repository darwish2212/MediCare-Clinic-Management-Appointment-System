using MediCare.Core.Entities;
using MediCare.Core.Interfaces.Repositories;
using MediCare.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace MediCare.Data.Repositories;

public class DoctorRepository : GenericRepository<Doctor>, IDoctorRepository
{
    public DoctorRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Doctor?> GetDoctorWithDetailsAsync(int id)
    {
        return await _dbSet
            .Include(d => d.ApplicationUser)
            .Include(d => d.Specialization)
            .Include(d => d.Schedules)
            .Include(d => d.Appointments)
            .FirstOrDefaultAsync(d => d.Id == id);
    }

    public async Task<Doctor?> GetByUserIdAsync(string userId)
    {
        return await _dbSet
            .Include(d => d.ApplicationUser)
            .Include(d => d.Specialization)
            .Include(d => d.Schedules)
            .FirstOrDefaultAsync(d => d.ApplicationUserId == userId);
    }

    public async Task<IEnumerable<Doctor>> GetApprovedDoctorsAsync(int? specializationId = null)
    {
        var query = _dbSet
            .Include(d => d.ApplicationUser)
            .Include(d => d.Specialization)
            .Include(d => d.Schedules)
            .Where(d => d.IsApproved && d.ApplicationUser != null && d.ApplicationUser.IsActive);

        if (specializationId.HasValue)
        {
            query = query.Where(d => d.SpecializationId == specializationId.Value);
        }

        return await query.OrderBy(d => d.ApplicationUser!.FullName).ToListAsync();
    }

    public async Task<IEnumerable<Doctor>> GetAllWithDetailsAsync()
    {
        return await _dbSet
            .Include(d => d.ApplicationUser)
            .Include(d => d.Specialization)
            .Include(d => d.Schedules)
            .OrderBy(d => d.ApplicationUser!.FullName)
            .ToListAsync();
    }
}
