using MediCare.Core.DTOs;

namespace MediCare.Core.Interfaces.Services;

public interface INotificationService
{
    Task SendAppointmentConfirmationAsync(AppointmentDto appointment);
    Task SendAppointmentReminderAsync(AppointmentDto appointment);
    Task SendAppointmentCancellationAsync(AppointmentDto appointment, string? reason);
    Task SendPrescriptionIssuedAsync(PrescriptionDto prescription);
}

public interface IEmailService
{
    Task<bool> SendEmailAsync(string toEmail, string toName, string subject, string htmlContent);
}

public interface ISmsService
{
    Task<bool> SendSmsAsync(string phoneNumber, string message);
}
