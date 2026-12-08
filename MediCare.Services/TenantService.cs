using MediCare.Core.DTOs;
using MediCare.Core.Entities;
using MediCare.Core.Enums;
using MediCare.Core.Interfaces;
using MediCare.Core.Interfaces.Services;
using Microsoft.AspNetCore.Identity;

namespace MediCare.Services;

public class TenantService : ITenantService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly UserManager<ApplicationUser> _userManager;

    public TenantService(IUnitOfWork unitOfWork, UserManager<ApplicationUser> userManager)
    {
        _unitOfWork = unitOfWork;
        _userManager = userManager;
    }

    public async Task<IEnumerable<TenantDto>> GetAllTenantsAsync()
    {
        var tenants = await _unitOfWork.Tenants.GetAllAsync();
        var dtos = new List<TenantDto>();

        foreach (var t in tenants)
        {
            var detailed = await _unitOfWork.Tenants.GetTenantWithDetailsAsync(t.Id);
            dtos.Add(MapToDto(detailed ?? t));
        }

        return dtos;
    }

    public async Task<TenantDto?> GetTenantByIdAsync(int id)
    {
        var tenant = await _unitOfWork.Tenants.GetTenantWithDetailsAsync(id);
        return tenant == null ? null : MapToDto(tenant);
    }

    public async Task<TenantDto?> GetTenantBySlugAsync(string slug)
    {
        var tenant = await _unitOfWork.Tenants.GetBySlugAsync(slug);
        return tenant == null ? null : MapToDto(tenant);
    }

    public async Task<TenantDto> CreateTenantAsync(CreateTenantDto dto)
    {
        var cleanSlug = dto.Slug.Trim().ToLower().Replace(" ", "-");
        var existing = await _unitOfWork.Tenants.GetBySlugAsync(cleanSlug);
        if (existing != null)
        {
            cleanSlug += $"-{Random.Shared.Next(100, 999)}";
        }

        int maxDoctors = dto.SubscriptionPlan switch
        {
            "Enterprise" => 50,
            "Professional" => 15,
            _ => 5
        };

        int maxAppointments = dto.SubscriptionPlan switch
        {
            "Enterprise" => 5000,
            "Professional" => 1000,
            _ => 200
        };

        var tenant = new Tenant
        {
            Name = dto.Name,
            Slug = cleanSlug,
            Email = dto.Email,
            Phone = dto.Phone,
            Address = dto.Address,
            SubscriptionPlan = dto.SubscriptionPlan,
            SubscriptionStatus = "Active",
            SubscriptionExpiresAt = DateTime.UtcNow.AddMonths(1), // 1 month trial / first billing cycle
            MaxDoctors = maxDoctors,
            MaxAppointmentsPerMonth = maxAppointments,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.Tenants.AddAsync(tenant);
        await _unitOfWork.CompleteAsync();

        // Create Admin user for this new Tenant
        if (!string.IsNullOrWhiteSpace(dto.AdminEmail) && !string.IsNullOrWhiteSpace(dto.AdminPassword))
        {
            var adminUser = new ApplicationUser
            {
                UserName = dto.AdminEmail,
                Email = dto.AdminEmail,
                FullName = dto.AdminFullName,
                TenantId = tenant.Id,
                EmailConfirmed = true,
                IsActive = true
            };

            var userResult = await _userManager.CreateAsync(adminUser, dto.AdminPassword);
            if (userResult.Succeeded)
            {
                await _userManager.AddToRoleAsync(adminUser, Roles.Admin);
            }
        }

        return MapToDto(tenant);
    }

    public async Task<bool> UpdateTenantStatusAsync(int id, bool isActive)
    {
        var tenant = await _unitOfWork.Tenants.GetByIdAsync(id);
        if (tenant == null) return false;

        tenant.IsActive = isActive;
        _unitOfWork.Tenants.Update(tenant);
        await _unitOfWork.CompleteAsync();
        return true;
    }

    public async Task<bool> UpdateSubscriptionPlanAsync(int id, string plan, string status, DateTime? expiresAt)
    {
        var tenant = await _unitOfWork.Tenants.GetByIdAsync(id);
        if (tenant == null) return false;

        tenant.SubscriptionPlan = plan;
        tenant.SubscriptionStatus = status;
        tenant.SubscriptionExpiresAt = expiresAt;

        tenant.MaxDoctors = plan switch
        {
            "Enterprise" => 50,
            "Professional" => 15,
            _ => 5
        };

        tenant.MaxAppointmentsPerMonth = plan switch
        {
            "Enterprise" => 5000,
            "Professional" => 1000,
            _ => 200
        };

        _unitOfWork.Tenants.Update(tenant);
        await _unitOfWork.CompleteAsync();
        return true;
    }

    public async Task<SaaSGlobalStatsDto> GetSaaSGlobalStatsAsync()
    {
        var allTenants = await _unitOfWork.Tenants.GetAllAsync();
        var activeCount = allTenants.Count(t => t.IsActive);
        var totalDoctors = await _unitOfWork.Doctors.CountAsync();
        var totalPatients = await _unitOfWork.Patients.CountAsync();
        var totalAppointments = await _unitOfWork.Appointments.CountAsync();

        // Estimate MRR: Enterprise = $299/mo, Pro = $99/mo, Starter = $29/mo
        decimal estimatedMrr = allTenants.Where(t => t.IsActive).Sum(t => t.SubscriptionPlan switch
        {
            "Enterprise" => 299.00m,
            "Professional" => 99.00m,
            _ => 29.00m
        });

        var topClinics = new List<TenantDto>();
        foreach (var t in allTenants.Take(6))
        {
            var detailed = await _unitOfWork.Tenants.GetTenantWithDetailsAsync(t.Id);
            topClinics.Add(MapToDto(detailed ?? t));
        }

        return new SaaSGlobalStatsDto
        {
            TotalClinics = allTenants.Count,
            ActiveClinics = activeCount,
            TotalDoctors = totalDoctors,
            TotalPatients = totalPatients,
            TotalAppointments = totalAppointments,
            EstimatedMonthlyRecurringRevenue = estimatedMrr,
            TopClinics = topClinics
        };
    }

    public async Task<bool> CanAddDoctorAsync(int tenantId)
    {
        var tenant = await _unitOfWork.Tenants.GetTenantWithDetailsAsync(tenantId);
        if (tenant == null || !tenant.IsActive) return false;

        return tenant.Doctors.Count < tenant.MaxDoctors;
    }

    public async Task<bool> CanBookAppointmentAsync(int tenantId)
    {
        var tenant = await _unitOfWork.Tenants.GetTenantWithDetailsAsync(tenantId);
        if (tenant == null || !tenant.IsActive) return false;

        var startOfMonth = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);
        var monthAppointmentsCount = tenant.Appointments.Count(a => a.CreatedAt >= startOfMonth);

        return monthAppointmentsCount < tenant.MaxAppointmentsPerMonth;
    }

    private static TenantDto MapToDto(Tenant t)
    {
        return new TenantDto
        {
            Id = t.Id,
            Name = t.Name,
            Slug = t.Slug,
            Email = t.Email,
            Phone = t.Phone,
            Address = t.Address,
            LogoUrl = t.LogoUrl,
            SubscriptionPlan = t.SubscriptionPlan,
            SubscriptionStatus = t.SubscriptionStatus,
            SubscriptionExpiresAt = t.SubscriptionExpiresAt,
            MaxDoctors = t.MaxDoctors,
            MaxAppointmentsPerMonth = t.MaxAppointmentsPerMonth,
            IsActive = t.IsActive,
            DoctorsCount = t.Doctors?.Count ?? 0,
            PatientsCount = t.Patients?.Count ?? 0,
            AppointmentsCount = t.Appointments?.Count ?? 0,
            CreatedAt = t.CreatedAt
        };
    }
}
