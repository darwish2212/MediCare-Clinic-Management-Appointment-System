using MediCare.Core.DTOs;
using MediCare.Core.Entities;
using MediCare.Core.Enums;
using MediCare.Core.Interfaces;
using MediCare.Core.Interfaces.Services;
using MediCare.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace MediCare.Web.Controllers;

[Authorize(Roles = Roles.Doctor)]
public class DoctorController : Controller
{
    private readonly IAppointmentService _appointmentService;
    private readonly IDoctorScheduleService _scheduleService;
    private readonly IMedicalRecordService _medicalRecordService;
    private readonly IPrescriptionService _prescriptionService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly UserManager<ApplicationUser> _userManager;

    public DoctorController(
        IAppointmentService appointmentService,
        IDoctorScheduleService scheduleService,
        IMedicalRecordService medicalRecordService,
        IPrescriptionService prescriptionService,
        IUnitOfWork unitOfWork,
        UserManager<ApplicationUser> userManager)
    {
        _appointmentService = appointmentService;
        _scheduleService = scheduleService;
        _medicalRecordService = medicalRecordService;
        _prescriptionService = prescriptionService;
        _unitOfWork = unitOfWork;
        _userManager = userManager;
    }

    private async Task<Doctor?> GetCurrentDoctorAsync()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return null;
        return await _unitOfWork.Doctors.GetByUserIdAsync(user.Id);
    }

    public async Task<IActionResult> Dashboard()
    {
        var doctor = await GetCurrentDoctorAsync();
        if (doctor == null) return RedirectToAction("AccessDenied", "Account");

        var todayAppointments = (await _appointmentService.GetDoctorAppointmentsAsync(doctor.Id, DateTime.Today)).ToList();
        var allAppointments = (await _appointmentService.GetDoctorAppointmentsAsync(doctor.Id)).ToList();

        ViewBag.Doctor = doctor;
        ViewBag.TodayAppointments = todayAppointments;
        ViewBag.TotalCompleted = allAppointments.Count(a => a.Status == AppointmentStatus.Completed);
        ViewBag.TotalPending = allAppointments.Count(a => a.Status == AppointmentStatus.Pending);
        ViewBag.TotalPatients = allAppointments.Select(a => a.PatientId).Distinct().Count();

        return View(allAppointments.Take(10).ToList());
    }

    public async Task<IActionResult> Appointments(DateTime? date, AppointmentStatus? status)
    {
        var doctor = await GetCurrentDoctorAsync();
        if (doctor == null) return RedirectToAction("AccessDenied", "Account");

        var appointments = await _appointmentService.GetDoctorAppointmentsAsync(doctor.Id, date);
        if (status.HasValue)
        {
            appointments = appointments.Where(a => a.Status == status.Value);
        }

        ViewBag.SelectedDate = date?.ToString("yyyy-MM-dd");
        ViewBag.SelectedStatus = status;

        return View(appointments);
    }

    [HttpGet]
    public async Task<IActionResult> Consultation(int id)
    {
        var doctor = await GetCurrentDoctorAsync();
        if (doctor == null) return RedirectToAction("AccessDenied", "Account");

        var apt = await _unitOfWork.Appointments.GetAppointmentWithDetailsAsync(id);
        if (apt == null || apt.DoctorId != doctor.Id)
        {
            return NotFound();
        }

        var existingRecord = await _medicalRecordService.GetRecordByAppointmentIdAsync(id);

        var model = new ConsultationViewModel
        {
            AppointmentId = apt.Id,
            DoctorId = doctor.Id,
            PatientId = apt.PatientId,
            DoctorName = doctor.ApplicationUser?.FullName ?? "Doctor",
            PatientName = apt.Patient?.ApplicationUser?.FullName ?? "Patient",
            PatientBloodGroup = apt.Patient?.BloodGroup,
            PatientEmergencyContact = apt.Patient?.EmergencyContact,
            PatientAllergies = apt.Patient?.Allergies,
            AppointmentDateTime = apt.AppointmentDateTime,
            Symptoms = existingRecord?.Symptoms ?? apt.Notes ?? string.Empty,
            Diagnosis = existingRecord?.Diagnosis ?? string.Empty,
            TreatmentNotes = existingRecord?.TreatmentNotes ?? string.Empty,
            Instructions = existingRecord?.Prescription?.Instructions ?? string.Empty
        };

        if (existingRecord?.Prescription != null)
        {
            model.Medicines = existingRecord.Prescription.Items.Select(i => new PrescriptionItemInputModel
            {
                MedicineName = i.MedicineName,
                Dosage = i.Dosage,
                Frequency = i.Frequency,
                DurationDays = i.DurationDays
            }).ToList();
        }

        // Add 2 default empty rows for quick input if empty
        if (!model.Medicines.Any())
        {
            model.Medicines.Add(new PrescriptionItemInputModel { MedicineName = "", Dosage = "1 tab", Frequency = "Twice daily", DurationDays = 7 });
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveConsultation(ConsultationViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model.Symptoms) || string.IsNullOrWhiteSpace(model.Diagnosis))
        {
            ModelState.AddModelError(string.Empty, "Symptoms and Diagnosis are required.");
            return View("Consultation", model);
        }

        // 1. Create or update medical record (which also marks appointment as Completed)
        var recordDto = await _medicalRecordService.CreateRecordAsync(new CreateMedicalRecordDto
        {
            AppointmentId = model.AppointmentId,
            DoctorId = model.DoctorId,
            PatientId = model.PatientId,
            Symptoms = model.Symptoms,
            Diagnosis = model.Diagnosis,
            TreatmentNotes = model.TreatmentNotes ?? string.Empty
        });

        // 2. Create Prescription if medicines are provided
        var validMedicines = model.Medicines
            .Where(m => !string.IsNullOrWhiteSpace(m.MedicineName))
            .Select(m => new PrescriptionItemDto
            {
                MedicineName = m.MedicineName,
                Dosage = m.Dosage,
                Frequency = m.Frequency,
                DurationDays = m.DurationDays
            })
            .ToList();

        if (validMedicines.Any())
        {
            await _prescriptionService.CreatePrescriptionAsync(new CreatePrescriptionDto
            {
                MedicalRecordId = recordDto.Id,
                DoctorId = model.DoctorId,
                PatientId = model.PatientId,
                Instructions = model.Instructions ?? string.Empty,
                Items = validMedicines
            });
        }

        TempData["SuccessMessage"] = "Consultation completed and medical record saved successfully!";
        return RedirectToAction(nameof(Appointments));
    }

    [HttpGet]
    public async Task<IActionResult> Schedule()
    {
        var doctor = await GetCurrentDoctorAsync();
        if (doctor == null) return RedirectToAction("AccessDenied", "Account");

        var schedules = await _scheduleService.GetDoctorSchedulesAsync(doctor.Id);
        ViewBag.Doctor = doctor;
        return View(schedules);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveSchedule(DayOfWeek dayOfWeek, TimeSpan startTime, TimeSpan endTime, int slotDurationMinutes, bool isActive)
    {
        var doctor = await GetCurrentDoctorAsync();
        if (doctor == null) return RedirectToAction("AccessDenied", "Account");

        await _scheduleService.AddOrUpdateScheduleAsync(new DoctorSchedule
        {
            DoctorId = doctor.Id,
            TenantId = doctor.TenantId,
            DayOfWeek = dayOfWeek,
            StartTime = startTime,
            EndTime = endTime,
            SlotDurationMinutes = slotDurationMinutes,
            IsActive = isActive
        });

        TempData["SuccessMessage"] = $"Schedule for {dayOfWeek} saved successfully.";
        return RedirectToAction(nameof(Schedule));
    }

    public async Task<IActionResult> Prescriptions()
    {
        var doctor = await GetCurrentDoctorAsync();
        if (doctor == null) return RedirectToAction("AccessDenied", "Account");

        var prescriptions = await _prescriptionService.GetPrescriptionsByDoctorIdAsync(doctor.Id);
        return View(prescriptions);
    }
}
