using MediCare.Core.DTOs;
using MediCare.Core.Entities;

namespace MediCare.Core.Interfaces.Services;

public interface ITenantService
{
    Task<IEnumerable<TenantDto>> GetAllTenantsAsync();
    Task<TenantDto?> GetTenantByIdAsync(int id);
    Task<TenantDto?> GetTenantBySlugAsync(string slug);
    Task<TenantDto> CreateTenantAsync(CreateTenantDto dto);
    Task<bool> UpdateTenantStatusAsync(int id, bool isActive);
    Task<bool> UpdateSubscriptionPlanAsync(int id, string plan, string status, DateTime? expiresAt);
    Task<SaaSGlobalStatsDto> GetSaaSGlobalStatsAsync();
    Task<bool> CanAddDoctorAsync(int tenantId);
    Task<bool> CanBookAppointmentAsync(int tenantId);
}
