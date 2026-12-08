using MediCare.Core.Interfaces.Repositories;

namespace MediCare.Core.Interfaces;

public interface IUnitOfWork : IDisposable
{
    ITenantRepository Tenants { get; }
    IAppointmentRepository Appointments { get; }
    IDoctorRepository Doctors { get; }
    IDoctorScheduleRepository DoctorSchedules { get; }
    IPatientRepository Patients { get; }
    IMedicalRecordRepository MedicalRecords { get; }
    IPrescriptionRepository Prescriptions { get; }
    ISpecializationRepository Specializations { get; }
    IGenericRepository<T> Repository<T>() where T : class;

    Task<int> CompleteAsync();
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
}

