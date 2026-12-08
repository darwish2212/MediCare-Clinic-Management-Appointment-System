using MediCare.Core.DTOs;

namespace MediCare.Core.Interfaces.Services;

public interface IAnalyticsService
{
    Task<DashboardStatsDto> GetAdminDashboardStatsAsync();
    Task<byte[]> ExportAppointmentsCsvAsync(DateTime? from = null, DateTime? to = null);
}
