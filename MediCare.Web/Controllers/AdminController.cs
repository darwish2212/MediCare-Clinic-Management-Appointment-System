using MediCare.Core.DTOs;
using MediCare.Core.Entities;
using MediCare.Core.Enums;
using MediCare.Core.Interfaces;
using MediCare.Core.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace MediCare.Web.Controllers;

[Authorize(Roles = $"{Roles.Admin},{Roles.SuperAdmin}")]
public class AdminController : Controller
{
    private readonly IAnalyticsService _analyticsService;
    private readonly IAppointmentService _appointmentService;
    private readonly ITenantService _tenantService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ITenantContext _tenantContext;

    public AdminController(
        IAnalyticsService analyticsService,
        IAppointmentService appointmentService,
        ITenantService tenantService,
        IUnitOfWork unitOfWork,
        UserManager<ApplicationUser> userManager,
        ITenantContext tenantContext)
    {
        _analyticsService = analyticsService;
        _appointmentService = appointmentService;
        _tenantService = tenantService;
        _unitOfWork = unitOfWork;
        _userManager = userManager;
        _tenantContext = tenantContext;
    }

    public async Task<IActionResult> Dashboard()
    {
        var stats = await _analyticsService.GetAdminDashboardStatsAsync();
        
        var tenantId = _tenantContext.CurrentTenantId;
        TenantDto? clinicInfo = null;
        if (tenantId.HasValue)
        {
            clinicInfo = await _tenantService.GetTenantByIdAsync(tenantId.Value);
        }
        ViewBag.ClinicInfo = clinicInfo;

        return View(stats);
    }

    public async Task<IActionResult> Doctors()
    {
        var doctors = await _unitOfWork.Doctors.GetAllWithDetailsAsync();
        ViewBag.Specializations = await _unitOfWork.Specializations.GetAllAsync();
        return View(doctors);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddDoctor(string fullName, string email, string password, int specializationId, decimal consultationFee, int experienceYears, string bio)
    {
        var tenantId = _tenantContext.CurrentTenantId;
        if (tenantId.HasValue)
        {
            var canAdd = await _tenantService.CanAddDoctorAsync(tenantId.Value);
            if (!canAdd)
            {
                TempData["ErrorMessage"] = "Your clinic has reached the maximum allowed doctors for its current subscription plan. Please upgrade to add more doctors.";
                return RedirectToAction(nameof(Doctors));
            }
        }

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            FullName = fullName,
            TenantId = tenantId,
            EmailConfirmed = true,
            IsActive = true
        };

        var result = await _userManager.CreateAsync(user, password);
        if (result.Succeeded)
        {
            await _userManager.AddToRoleAsync(user, Roles.Doctor);

            var doctor = new Doctor
            {
                ApplicationUserId = user.Id,
                TenantId = tenantId,
                SpecializationId = specializationId,
                ConsultationFee = consultationFee,
                ExperienceYears = experienceYears,
                Bio = bio ?? string.Empty,
                IsApproved = true
            };

            await _unitOfWork.Doctors.AddAsync(doctor);
            await _unitOfWork.CompleteAsync();

            // Add standard default weekly schedule (Sun-Thu, 9am - 3pm)
            var days = new[] { DayOfWeek.Sunday, DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday };
            foreach (var day in days)
            {
                await _unitOfWork.DoctorSchedules.AddAsync(new DoctorSchedule
                {
                    DoctorId = doctor.Id,
                    TenantId = tenantId,
                    DayOfWeek = day,
                    StartTime = new TimeSpan(9, 0, 0),
                    EndTime = new TimeSpan(15, 0, 0),
                    SlotDurationMinutes = 30,
                    IsActive = true
                });
            }
            await _unitOfWork.CompleteAsync();

            TempData["SuccessMessage"] = $"Doctor '{fullName}' added successfully!";
        }
        else
        {
            TempData["ErrorMessage"] = string.Join(", ", result.Errors.Select(e => e.Description));
        }

        return RedirectToAction(nameof(Doctors));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleDoctorApproval(int doctorId)
    {
        var doc = await _unitOfWork.Doctors.GetByIdAsync(doctorId);
        if (doc != null)
        {
            doc.IsApproved = !doc.IsApproved;
            _unitOfWork.Doctors.Update(doc);
            await _unitOfWork.CompleteAsync();
            TempData["SuccessMessage"] = $"Doctor approval status changed to {(doc.IsApproved ? "Approved" : "Pending")}.";
        }
        return RedirectToAction(nameof(Doctors));
    }

    public async Task<IActionResult> Appointments(AppointmentStatus? status)
    {
        var appointments = await _unitOfWork.Appointments.GetRecentAppointmentsAsync(300);
        if (status.HasValue)
        {
            appointments = appointments.Where(a => a.Status == status.Value);
        }
        ViewBag.SelectedStatus = status;
        return View(appointments);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateAppointmentStatus(int id, AppointmentStatus newStatus)
    {
        await _appointmentService.UpdateStatusAsync(id, newStatus);
        TempData["SuccessMessage"] = $"Appointment status updated to {newStatus}.";
        return RedirectToAction(nameof(Appointments));
    }

    public async Task<IActionResult> Patients()
    {
        var patients = await _unitOfWork.Patients.GetAllWithDetailsAsync();
        return View(patients);
    }

    public async Task<IActionResult> ExportAppointments()
    {
        var csvBytes = await _analyticsService.ExportAppointmentsCsvAsync();
        return File(csvBytes, "text/csv", $"Appointments_Export_{DateTime.UtcNow:yyyyMMdd_HHmm}.csv");
    }

    public async Task<IActionResult> Settings()
    {
        var tenantId = _tenantContext.CurrentTenantId;
        if (!tenantId.HasValue)
        {
            TempData["ErrorMessage"] = "No active clinic selected.";
            return RedirectToAction(nameof(Dashboard));
        }

        var tenant = await _tenantService.GetTenantByIdAsync(tenantId.Value);
        return View(tenant);
    }
}
