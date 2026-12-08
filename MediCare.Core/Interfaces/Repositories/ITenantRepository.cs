using MediCare.Core.Entities;

namespace MediCare.Core.Interfaces.Repositories;

public interface ITenantRepository : IGenericRepository<Tenant>
{
    Task<Tenant?> GetBySlugAsync(string slug);
    Task<Tenant?> GetTenantWithDetailsAsync(int id);
    Task<IEnumerable<Tenant>> GetAllActiveTenantsAsync();
}
