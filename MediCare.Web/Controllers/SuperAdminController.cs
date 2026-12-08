using MediCare.Core.DTOs;
using MediCare.Core.Entities;
using MediCare.Core.Enums;
using MediCare.Core.Interfaces;
using MediCare.Core.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MediCare.Web.Controllers;

[Authorize(Roles = Roles.SuperAdmin)]
public class SuperAdminController : Controller
{
    private readonly ITenantService _tenantService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ITenantContext _tenantContext;

    public SuperAdminController(
        ITenantService tenantService,
        IUnitOfWork unitOfWork,
        ITenantContext tenantContext)
    {
        _tenantService = tenantService;
        _unitOfWork = unitOfWork;
        _tenantContext = tenantContext;
    }

    public async Task<IActionResult> Dashboard()
    {
        var stats = await _tenantService.GetSaaSGlobalStatsAsync();
        return View(stats);
    }

    public async Task<IActionResult> Clinics()
    {
        var clinics = await _tenantService.GetAllTenantsAsync();
        return View(clinics);
    }

    [HttpGet]
    public IActionResult CreateClinic()
    {
        return View(new CreateTenantDto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateClinic(CreateTenantDto dto)
    {
        if (!ModelState.IsValid)
        {
            return View(dto);
        }

        try
        {
            await _tenantService.CreateTenantAsync(dto);
            TempData["SuccessMessage"] = $"Clinic '{dto.Name}' was successfully created!";
            return RedirectToAction(nameof(Clinics));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(dto);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleClinicStatus(int id)
    {
        var tenant = await _unitOfWork.Tenants.GetByIdAsync(id);
        if (tenant != null)
        {
            await _tenantService.UpdateTenantStatusAsync(id, !tenant.IsActive);
            TempData["SuccessMessage"] = $"Clinic '{tenant.Name}' status updated to {(tenant.IsActive ? "Active" : "Suspended")}.";
        }
        return RedirectToAction(nameof(Clinics));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateSubscription(int id, string plan, string status, int months = 1)
    {
        var expiresAt = DateTime.UtcNow.AddMonths(months);
        await _tenantService.UpdateSubscriptionPlanAsync(id, plan, status, expiresAt);
        TempData["SuccessMessage"] = "Subscription plan updated successfully.";
        return RedirectToAction(nameof(Clinics));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult SwitchTenantContext(int? tenantId)
    {
        _tenantContext.SetTenantId(tenantId);
        TempData["SuccessMessage"] = tenantId.HasValue 
            ? $"Switched context to Clinic #{tenantId}."
            : "Switched to Global SaaS view.";

        return RedirectToAction(nameof(Dashboard));
    }
}
