using MediCare.Core.Entities;

namespace MediCare.Core.Interfaces.Repositories;

public interface IPatientRepository : IGenericRepository<Patient>
{
    Task<Patient?> GetPatientWithDetailsAsync(int id);
    Task<Patient?> GetByUserIdAsync(string userId);
    Task<IEnumerable<Patient>> GetAllWithDetailsAsync();
}
