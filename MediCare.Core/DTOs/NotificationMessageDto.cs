using MediCare.Core.Enums;

namespace MediCare.Core.DTOs;

public class NotificationMessageDto
{
    public NotificationType Type { get; set; } = NotificationType.Email;
    public string RecipientEmail { get; set; } = string.Empty;
    public string RecipientPhone { get; set; } = string.Empty;
    public string RecipientName { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public bool IsHtml { get; set; } = true;
}
