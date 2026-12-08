using System.Diagnostics;
using MediCare.Core.Interfaces;
using MediCare.Core.Interfaces.Services;
using MediCare.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace MediCare.Web.Controllers;

public class HomeController : Controller
{
    private readonly ITenantService _tenantService;
    private readonly IUnitOfWork _unitOfWork;

    public HomeController(ITenantService tenantService, IUnitOfWork unitOfWork)
    {
        _tenantService = tenantService;
        _unitOfWork = unitOfWork;
    }

    public async Task<IActionResult> Index()
    {
        var saasStats = await _tenantService.GetSaaSGlobalStatsAsync();
        var specializations = await _unitOfWork.Specializations.GetSpecializationsWithDoctorCountAsync();
        var activeClinics = await _unitOfWork.Tenants.GetAllActiveTenantsAsync();
        var topDoctors = (await _unitOfWork.Doctors.GetApprovedDoctorsAsync()).Take(4).ToList();

        ViewBag.Stats = saasStats;
        ViewBag.Specializations = specializations;
        ViewBag.ActiveClinics = activeClinics;
        ViewBag.TopDoctors = topDoctors;

        return View();
    }

    public IActionResult Pricing()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
