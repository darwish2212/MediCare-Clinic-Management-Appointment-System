using MediCare.Core.Entities;
using MediCare.Core.Interfaces;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace MediCare.Data.Context;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    private readonly ITenantContext? _tenantContext;

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, ITenantContext? tenantContext = null)
        : base(options)
    {
        _tenantContext = tenantContext;
    }

    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<Doctor> Doctors => Set<Doctor>();
    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<DoctorSchedule> DoctorSchedules => Set<DoctorSchedule>();
    public DbSet<MedicalRecord> MedicalRecords => Set<MedicalRecord>();
    public DbSet<Prescription> Prescriptions => Set<Prescription>();
    public DbSet<PrescriptionItem> PrescriptionItems => Set<PrescriptionItem>();
    public DbSet<RecordAttachment> RecordAttachments => Set<RecordAttachment>();
    public DbSet<Specialization> Specializations => Set<Specialization>();
    public DbSet<Notification> Notifications => Set<Notification>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Apply entity configurations
        builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

        // Multi-Tenancy Global Query Filters:
        // When a specific tenant context is active (not null), only return that tenant's records.
        // SuperAdmin / Global scope (null tenant) sees all data.
        builder.Entity<Doctor>().HasQueryFilter(e => _tenantContext == null || _tenantContext.CurrentTenantId == null || e.TenantId == _tenantContext.CurrentTenantId);
        builder.Entity<Patient>().HasQueryFilter(e => _tenantContext == null || _tenantContext.CurrentTenantId == null || e.TenantId == _tenantContext.CurrentTenantId);
        builder.Entity<Appointment>().HasQueryFilter(e => _tenantContext == null || _tenantContext.CurrentTenantId == null || e.TenantId == _tenantContext.CurrentTenantId);
        builder.Entity<DoctorSchedule>().HasQueryFilter(e => _tenantContext == null || _tenantContext.CurrentTenantId == null || e.TenantId == _tenantContext.CurrentTenantId);
        builder.Entity<MedicalRecord>().HasQueryFilter(e => _tenantContext == null || _tenantContext.CurrentTenantId == null || e.TenantId == _tenantContext.CurrentTenantId);
        builder.Entity<Prescription>().HasQueryFilter(e => _tenantContext == null || _tenantContext.CurrentTenantId == null || e.TenantId == _tenantContext.CurrentTenantId);
        builder.Entity<Notification>().HasQueryFilter(e => _tenantContext == null || _tenantContext.CurrentTenantId == null || e.TenantId == _tenantContext.CurrentTenantId);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // Automatically populate TenantId for newly added tenant-aware entities
        var currentTenantId = _tenantContext?.CurrentTenantId;
        if (currentTenantId.HasValue)
        {
            foreach (var entry in ChangeTracker.Entries<ITenantEntity>())
            {
                if (entry.State == EntityState.Added && !entry.Entity.TenantId.HasValue)
                {
                    entry.Entity.TenantId = currentTenantId.Value;
                }
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}
