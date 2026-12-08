using MediCare.Core.Enums;
using MediCare.Core.Interfaces;

namespace MediCare.Core.Entities;

public class Notification : ITenantEntity
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public NotificationType Type { get; set; } = NotificationType.Appointment;
    public bool IsRead { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int? TenantId { get; set; }

    public virtual ApplicationUser? User { get; set; }
    public virtual Tenant? Tenant { get; set; }
}
