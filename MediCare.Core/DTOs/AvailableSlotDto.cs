namespace MediCare.Core.DTOs;

public class AvailableSlotDto
{
    public DateTime SlotDateTime { get; set; }
    public string FormattedTime { get; set; } = string.Empty;
    public bool IsAvailable { get; set; }
    public string? Reason { get; set; }
}
