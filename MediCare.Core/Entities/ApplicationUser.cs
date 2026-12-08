using MediCare.Core.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace MediCare.Core.Entities;

public class ApplicationUser : IdentityUser, ITenantEntity
{
    public string FullName { get; set; } = string.Empty;
    public string? ProfilePictureUrl { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // SaaS Multi-Tenancy
    public int? TenantId { get; set; }
    public virtual Tenant? Tenant { get; set; }

    // Navigation properties
    public virtual Doctor? Doctor { get; set; }
    public virtual Patient? Patient { get; set; }
}

