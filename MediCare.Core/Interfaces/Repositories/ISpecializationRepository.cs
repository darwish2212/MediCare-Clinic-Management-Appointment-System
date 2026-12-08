using MediCare.Core.Entities;

namespace MediCare.Core.Interfaces.Repositories;

public interface ISpecializationRepository : IGenericRepository<Specialization>
{
    Task<IEnumerable<Specialization>> GetSpecializationsWithDoctorCountAsync();
}
