using MediCare.Core.DTOs;
using MediCare.Core.Entities;
using MediCare.Core.Enums;
using MediCare.Core.Interfaces;
using MediCare.Core.Interfaces.Services;
using Microsoft.Extensions.Logging;

namespace MediCare.Services;

public class NotificationService : INotificationService, IEmailService, ISmsService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<NotificationService> _logger;

    public NotificationService(IUnitOfWork unitOfWork, ILogger<NotificationService> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task SendAppointmentConfirmationAsync(AppointmentDto appointment)
    {
        var subject = $"Appointment Confirmed - Dr. {appointment.DoctorName}";
        var body = $"<p>Dear {appointment.PatientName},</p><p>Your appointment with Dr. {appointment.DoctorName} ({appointment.SpecializationName}) is scheduled for <strong>{appointment.AppointmentDateTime:f}</strong>.</p><p>Consultation Fee: ${appointment.Fee}</p>";

        _logger.LogInformation("Sending confirmation email for Appointment #{Id} to {Email}", appointment.Id, appointment.PatientEmail);
        await SendEmailAsync(appointment.PatientEmail, appointment.PatientName, subject, body);

        if (!string.IsNullOrEmpty(appointment.PatientPhone))
        {
            await SendSmsAsync(appointment.PatientPhone, $"MediCare: Your appointment with Dr. {appointment.DoctorName} is confirmed for {appointment.AppointmentDateTime:g}.");
        }
    }

    public async Task SendAppointmentReminderAsync(AppointmentDto appointment)
    {
        var subject = $"Reminder: Upcoming Appointment with Dr. {appointment.DoctorName}";
        var body = $"<p>Dear {appointment.PatientName},</p><p>This is a friendly reminder for your appointment tomorrow at <strong>{appointment.AppointmentDateTime:t}</strong>.</p>";

        await SendEmailAsync(appointment.PatientEmail, appointment.PatientName, subject, body);

        if (!string.IsNullOrEmpty(appointment.PatientPhone))
        {
            await SendSmsAsync(appointment.PatientPhone, $"MediCare Reminder: Appointment with Dr. {appointment.DoctorName} tomorrow at {appointment.AppointmentDateTime:t}.");
        }
    }

    public async Task SendAppointmentCancellationAsync(AppointmentDto appointment, string? reason)
    {
        var reasonText = string.IsNullOrWhiteSpace(reason) ? "No reason specified." : reason;
        var subject = "Appointment Cancellation Notification";
        var body = $"<p>Dear {appointment.PatientName},</p><p>Your appointment on {appointment.AppointmentDateTime:f} has been cancelled.</p><p>Reason: {reasonText}</p>";

        await SendEmailAsync(appointment.PatientEmail, appointment.PatientName, subject, body);

        if (!string.IsNullOrEmpty(appointment.PatientPhone))
        {
            await SendSmsAsync(appointment.PatientPhone, $"MediCare: Your appointment on {appointment.AppointmentDateTime:g} has been cancelled. Reason: {reasonText}");
        }
    }

    public async Task SendPrescriptionIssuedAsync(PrescriptionDto prescription)
    {
        var subject = $"New Prescription Issued - Dr. {prescription.DoctorName}";
        var body = $"<p>Dear {prescription.PatientName},</p><p>Dr. {prescription.DoctorName} has issued a new prescription for you on {prescription.PrescriptionDate:d}. You can view and download it from your patient portal.</p>";

        _logger.LogInformation("Prescription notification sent for Patient #{PatientId}", prescription.PatientId);
    }

    public Task<bool> SendEmailAsync(string toEmail, string toName, string subject, string htmlContent)
    {
        // Mock email sender (in production, integrate SendGrid/SMTP/AWS SES)
        _logger.LogInformation("[EMAIL SENT] To: {ToEmail} ({ToName}) | Subject: {Subject}", toEmail, toName, subject);
        return Task.FromResult(true);
    }

    public Task<bool> SendSmsAsync(string phoneNumber, string message)
    {
        // Mock SMS sender (in production, integrate Twilio)
        _logger.LogInformation("[SMS SENT] To: {Phone} | Message: {Message}", phoneNumber, message);
        return Task.FromResult(true);
    }
}
