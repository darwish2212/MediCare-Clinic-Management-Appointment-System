using MediCare.Core.Entities;
using MediCare.Core.Interfaces.Repositories;
using MediCare.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace MediCare.Data.Repositories;

public class SpecializationRepository : GenericRepository<Specialization>, ISpecializationRepository
{
    public SpecializationRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Specialization>> GetSpecializationsWithDoctorCountAsync()
    {
        return await _dbSet
            .Include(s => s.Doctors)
            .OrderBy(s => s.Name)
            .ToListAsync();
    }
}
