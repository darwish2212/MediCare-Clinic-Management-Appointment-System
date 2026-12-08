using MediCare.Core.Entities;

namespace MediCare.Core.Interfaces.Repositories;

public interface IDoctorRepository : IGenericRepository<Doctor>
{
    Task<Doctor?> GetDoctorWithDetailsAsync(int id);
    Task<Doctor?> GetByUserIdAsync(string userId);
    Task<IEnumerable<Doctor>> GetApprovedDoctorsAsync(int? specializationId = null);
    Task<IEnumerable<Doctor>> GetAllWithDetailsAsync();
}
