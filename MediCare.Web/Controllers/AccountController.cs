using MediCare.Core.Entities;
using MediCare.Core.Enums;
using MediCare.Core.Interfaces;
using MediCare.Core.Interfaces.Services;
using MediCare.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace MediCare.Web.Controllers;

public class AccountController : Controller
{
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ITenantService _tenantService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ITenantContext _tenantContext;

    public AccountController(
        SignInManager<ApplicationUser> signInManager,
        UserManager<ApplicationUser> userManager,
        ITenantService tenantService,
        IUnitOfWork unitOfWork,
        ITenantContext tenantContext)
    {
        _signInManager = signInManager;
        _userManager = userManager;
        _tenantService = tenantService;
        _unitOfWork = unitOfWork;
        _tenantContext = tenantContext;
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToUserDashboard();
        }

        ViewData["ReturnUrl"] = returnUrl;
        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = await _userManager.FindByEmailAsync(model.Email);
        if (user == null || !user.IsActive)
        {
            ModelState.AddModelError(string.Empty, "Invalid login attempt or account is disabled.");
            return View(model);
        }

        var result = await _signInManager.PasswordSignInAsync(user, model.Password, model.RememberMe, lockoutOnFailure: false);
        if (result.Succeeded)
        {
            // Set session tenant if applicable
            if (user.TenantId.HasValue)
            {
                _tenantContext.SetTenantId(user.TenantId.Value);
            }

            if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            {
                return Redirect(model.ReturnUrl);
            }

            return await RedirectUserBasedOnRoleAsync(user);
        }

        ModelState.AddModelError(string.Empty, "Invalid email or password.");
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> QuickDemoLogin(string role)
    {
        string email = role.ToLowerInvariant() switch
        {
            "superadmin" => "superadmin@medicare.com",
            "admin" => "admin.alamal@medicare.com",
            "doctor" => "ahmed.doctor@medicare.com",
            "patient" => "tarek.patient@medicare.com",
            _ => "superadmin@medicare.com"
        };

        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            TempData["ErrorMessage"] = $"Demo account for {role} was not found. Please ensure DB is seeded.";
            return RedirectToAction(nameof(Login));
        }

        await _signInManager.SignInAsync(user, isPersistent: false);
        _tenantContext.SetTenantId(user.TenantId);

        return await RedirectUserBasedOnRoleAsync(user);
    }

    [HttpGet]
    public async Task<IActionResult> Register()
    {
        var tenants = await _unitOfWork.Tenants.GetAllActiveTenantsAsync();
        ViewBag.Clinics = tenants;
        return View(new RegisterPatientViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterPatientViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Clinics = await _unitOfWork.Tenants.GetAllActiveTenantsAsync();
            return View(model);
        }

        var user = new ApplicationUser
        {
            UserName = model.Email,
            Email = model.Email,
            PhoneNumber = model.PhoneNumber,
            FullName = model.FullName,
            TenantId = model.TenantId,
            EmailConfirmed = true,
            IsActive = true
        };

        var result = await _userManager.CreateAsync(user, model.Password);
        if (result.Succeeded)
        {
            await _userManager.AddToRoleAsync(user, Roles.Patient);

            var patient = new Patient
            {
                ApplicationUserId = user.Id,
                TenantId = model.TenantId,
                BloodGroup = model.BloodGroup,
                EmergencyContact = model.EmergencyContact,
                Allergies = model.Allergies
            };

            await _unitOfWork.Patients.AddAsync(patient);
            await _unitOfWork.CompleteAsync();

            await _signInManager.SignInAsync(user, isPersistent: false);
            return RedirectToAction("Dashboard", "Patient");
        }

        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }

        ViewBag.Clinics = await _unitOfWork.Tenants.GetAllActiveTenantsAsync();
        return View(model);
    }

    [HttpGet]
    public IActionResult RegisterClinic(string? plan = "Professional")
    {
        return View(new RegisterClinicViewModel { SubscriptionPlan = plan ?? "Professional" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RegisterClinic(RegisterClinicViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            var tenantDto = await _tenantService.CreateTenantAsync(new Core.DTOs.CreateTenantDto
            {
                Name = model.ClinicName,
                Slug = model.Slug,
                Email = model.ClinicEmail,
                Phone = model.ClinicPhone,
                Address = model.ClinicAddress,
                SubscriptionPlan = model.SubscriptionPlan,
                AdminFullName = model.AdminFullName,
                AdminEmail = model.AdminEmail,
                AdminPassword = model.AdminPassword
            });

            var adminUser = await _userManager.FindByEmailAsync(model.AdminEmail);
            if (adminUser != null)
            {
                await _signInManager.SignInAsync(adminUser, isPersistent: false);
                _tenantContext.SetTenantId(tenantDto.Id);
                return RedirectToAction("Dashboard", "Admin");
            }

            TempData["SuccessMessage"] = "Your clinic has been registered! Please log in with your admin credentials.";
            return RedirectToAction(nameof(Login));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, $"Error registering clinic: {ex.Message}");
            return View(model);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        _tenantContext.SetTenantId(null);
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult AccessDenied()
    {
        return View();
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Profile()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return RedirectToAction(nameof(Login));
        return View(user);
    }

    private async Task<IActionResult> RedirectUserBasedOnRoleAsync(ApplicationUser user)
    {
        if (await _userManager.IsInRoleAsync(user, Roles.SuperAdmin))
        {
            return RedirectToAction("Dashboard", "SuperAdmin");
        }
        if (await _userManager.IsInRoleAsync(user, Roles.Admin))
        {
            return RedirectToAction("Dashboard", "Admin");
        }
        if (await _userManager.IsInRoleAsync(user, Roles.Doctor))
        {
            return RedirectToAction("Dashboard", "Doctor");
        }
        if (await _userManager.IsInRoleAsync(user, Roles.Patient))
        {
            return RedirectToAction("Dashboard", "Patient");
        }

        return RedirectToAction("Index", "Home");
    }

    private IActionResult RedirectToUserDashboard()
    {
        if (User.IsInRole(Roles.SuperAdmin)) return RedirectToAction("Dashboard", "SuperAdmin");
        if (User.IsInRole(Roles.Admin)) return RedirectToAction("Dashboard", "Admin");
        if (User.IsInRole(Roles.Doctor)) return RedirectToAction("Dashboard", "Doctor");
        if (User.IsInRole(Roles.Patient)) return RedirectToAction("Dashboard", "Patient");
        return RedirectToAction("Index", "Home");
    }
}
