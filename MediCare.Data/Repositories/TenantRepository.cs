using MediCare.Core.Entities;
using MediCare.Core.Interfaces.Repositories;
using MediCare.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace MediCare.Data.Repositories;

public class TenantRepository : GenericRepository<Tenant>, ITenantRepository
{
    public TenantRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Tenant?> GetBySlugAsync(string slug)
    {
        return await _dbSet
            .Include(t => t.Doctors)
            .Include(t => t.Patients)
            .FirstOrDefaultAsync(t => t.Slug.ToLower() == slug.ToLower());
    }

    public async Task<Tenant?> GetTenantWithDetailsAsync(int id)
    {
        return await _dbSet
            .Include(t => t.Doctors)
                .ThenInclude(d => d.Specialization)
            .Include(t => t.Doctors)
                .ThenInclude(d => d.ApplicationUser)
            .Include(t => t.Patients)
            .Include(t => t.Appointments)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<IEnumerable<Tenant>> GetAllActiveTenantsAsync()
    {
        return await _dbSet
            .Where(t => t.IsActive)
            .Include(t => t.Doctors)
            .Include(t => t.Patients)
            .Include(t => t.Appointments)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();
    }
}
