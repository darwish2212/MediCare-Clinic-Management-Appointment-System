using System.Globalization;
using System.Text;
using MediCare.Core.DTOs;
using MediCare.Core.Enums;
using MediCare.Core.Interfaces;
using MediCare.Core.Interfaces.Services;

namespace MediCare.Services;

public class AnalyticsService : IAnalyticsService
{
    private readonly IUnitOfWork _unitOfWork;

    public AnalyticsService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<DashboardStatsDto> GetAdminDashboardStatsAsync()
    {
        var totalDoctors = await _unitOfWork.Doctors.CountAsync(d => d.IsApproved);
        var totalPatients = await _unitOfWork.Patients.CountAsync();
        var allAppointments = await _unitOfWork.Appointments.GetAllAsync();

        var totalAppointments = allAppointments.Count;
        var pendingAppointments = allAppointments.Count(a => a.Status == AppointmentStatus.Pending);
        var confirmedAppointments = allAppointments.Count(a => a.Status == AppointmentStatus.Confirmed);
        var completedAppointments = allAppointments.Count(a => a.Status == AppointmentStatus.Completed);

        var totalRevenue = allAppointments
            .Where(a => a.Status == AppointmentStatus.Completed)
            .Sum(a => a.Fee);

        var thisMonth = DateTime.UtcNow.Month;
        var thisYear = DateTime.UtcNow.Year;
        var thisMonthRevenue = allAppointments
            .Where(a => a.Status == AppointmentStatus.Completed &&
                        a.AppointmentDateTime.Month == thisMonth &&
                        a.AppointmentDateTime.Year == thisYear)
            .Sum(a => a.Fee);

        // Monthly stats for the last 6 months
        var monthlyStats = new List<MonthlyAppointmentStatDto>();
        for (int i = 5; i >= 0; i--)
        {
            var date = DateTime.UtcNow.AddMonths(-i);
            var m = date.Month;
            var y = date.Year;

            var monthApts = allAppointments
                .Where(a => a.AppointmentDateTime.Month == m && a.AppointmentDateTime.Year == y)
                .ToList();

            monthlyStats.Add(new MonthlyAppointmentStatDto
            {
                MonthName = date.ToString("MMM yyyy", CultureInfo.InvariantCulture),
                AppointmentCount = monthApts.Count,
                Revenue = monthApts.Where(a => a.Status == AppointmentStatus.Completed).Sum(a => a.Fee)
            });
        }

        // Specializations stats
        var specializations = await _unitOfWork.Specializations.GetSpecializationsWithDoctorCountAsync();
        var topSpecs = specializations.Select(s => new SpecializationStatDto
        {
            SpecializationName = s.Name,
            DoctorCount = s.Doctors.Count,
            AppointmentCount = s.Doctors.SelectMany(d => d.Appointments).Count()
        })
        .OrderByDescending(s => s.DoctorCount)
        .Take(5)
        .ToList();

        // Recent appointments
        var recent = await _unitOfWork.Appointments.GetRecentAppointmentsAsync(8);
        var recentDtos = recent.Select(a => new RecentAppointmentStatDto
        {
            Id = a.Id,
            PatientName = a.Patient?.ApplicationUser?.FullName ?? "Patient",
            DoctorName = a.Doctor?.ApplicationUser?.FullName ?? "Doctor",
            Specialization = a.Doctor?.Specialization?.Name ?? "General",
            DateTime = a.AppointmentDateTime,
            Status = a.Status.ToString(),
            Fee = a.Fee
        }).ToList();

        return new DashboardStatsDto
        {
            TotalDoctors = totalDoctors,
            TotalPatients = totalPatients,
            TotalAppointments = totalAppointments,
            PendingAppointments = pendingAppointments,
            ConfirmedAppointments = confirmedAppointments,
            CompletedAppointments = completedAppointments,
            TotalRevenue = totalRevenue,
            ThisMonthRevenue = thisMonthRevenue,
            MonthlyAppointments = monthlyStats,
            TopSpecializations = topSpecs,
            RecentAppointments = recentDtos
        };
    }

    public async Task<byte[]> ExportAppointmentsCsvAsync(DateTime? from = null, DateTime? to = null)
    {
        var startDate = from ?? DateTime.UtcNow.AddMonths(-1);
        var endDate = to ?? DateTime.UtcNow.AddDays(7);

        var appointments = await _unitOfWork.Appointments.GetAppointmentsByDateRangeAsync(startDate, endDate);

        var sb = new StringBuilder();
        sb.AppendLine("ID,Date,Time,Patient Name,Doctor Name,Specialization,Fee,Status,Notes");

        foreach (var apt in appointments)
        {
            var pName = apt.Patient?.ApplicationUser?.FullName?.Replace(",", " ") ?? "N/A";
            var dName = apt.Doctor?.ApplicationUser?.FullName?.Replace(",", " ") ?? "N/A";
            var spec = apt.Doctor?.Specialization?.Name?.Replace(",", " ") ?? "N/A";
            var notes = apt.Notes?.Replace(",", " ").Replace("\n", " ").Replace("\r", "") ?? "";

            sb.AppendLine($"{apt.Id},{apt.AppointmentDateTime:yyyy-MM-dd},{apt.AppointmentDateTime:HH:mm},{pName},{dName},{spec},{apt.Fee:F2},{apt.Status},{notes}");
        }

        return Encoding.UTF8.GetBytes(sb.ToString());
    }
}
