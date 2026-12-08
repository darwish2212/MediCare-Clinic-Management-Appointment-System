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

[Authorize(Roles = Roles.Patient)]
public class PatientController : Controller
{
    private readonly IAppointmentService _appointmentService;
    private readonly IDoctorScheduleService _scheduleService;
    private readonly IMedicalRecordService _medicalRecordService;
    private readonly IPrescriptionService _prescriptionService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly UserManager<ApplicationUser> _userManager;

    public PatientController(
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

    private async Task<Patient?> GetCurrentPatientAsync()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return null;
        return await _unitOfWork.Patients.GetByUserIdAsync(user.Id);
    }

    public async Task<IActionResult> Dashboard()
    {
        var patient = await GetCurrentPatientAsync();
        if (patient == null) return RedirectToAction("AccessDenied", "Account");

        var appointments = (await _appointmentService.GetPatientAppointmentsAsync(patient.Id)).ToList();
        var nextAppointment = appointments.FirstOrDefault(a => a.AppointmentDateTime >= DateTime.UtcNow && a.Status != AppointmentStatus.Cancelled);
        var recentPrescriptions = (await _prescriptionService.GetPrescriptionsByPatientIdAsync(patient.Id)).Take(3).ToList();

        ViewBag.Patient = patient;
        ViewBag.NextAppointment = nextAppointment;
        ViewBag.RecentPrescriptions = recentPrescriptions;
        ViewBag.TotalVisits = appointments.Count(a => a.Status == AppointmentStatus.Completed);

        return View(appointments.Take(5).ToList());
    }

    [HttpGet]
    public async Task<IActionResult> Book(int? doctorId, int? specializationId, int? tenantId)
    {
        var patient = await GetCurrentPatientAsync();
        if (patient == null) return RedirectToAction("AccessDenied", "Account");

        var specializations = (await _unitOfWork.Specializations.GetAllAsync()).ToList();
        var clinics = (await _unitOfWork.Tenants.GetAllActiveTenantsAsync()).ToList();

        var doctorsQuery = await _unitOfWork.Doctors.GetApprovedDoctorsAsync(specializationId);
        var doctorsList = doctorsQuery.ToList();

        if (tenantId.HasValue)
        {
            doctorsList = doctorsList.Where(d => d.TenantId == tenantId.Value).ToList();
        }

        var model = new BookAppointmentViewModel
        {
            DoctorId = doctorId ?? (doctorsList.FirstOrDefault()?.Id ?? 0),
            SpecializationId = specializationId,
            TenantId = tenantId,
            Specializations = specializations,
            ActiveClinics = clinics,
            AvailableDoctors = doctorsList,
            AppointmentDate = DateTime.Today.AddDays(1)
        };

        if (model.DoctorId > 0)
        {
            model.Doctor = await _unitOfWork.Doctors.GetDoctorWithDetailsAsync(model.DoctorId);
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Book(BookAppointmentViewModel model)
    {
        var patient = await GetCurrentPatientAsync();
        if (patient == null) return RedirectToAction("AccessDenied", "Account");

        if (string.IsNullOrWhiteSpace(model.SelectedTimeSlot))
        {
            ModelState.AddModelError(nameof(model.SelectedTimeSlot), "Please pick an available time slot.");
        }

        if (!DateTime.TryParse($"{model.AppointmentDate:yyyy-MM-dd} {model.SelectedTimeSlot}", out var fullDateTime))
        {
            ModelState.AddModelError(string.Empty, "Invalid date and time selected.");
        }

        if (!ModelState.IsValid)
        {
            model.Specializations = (await _unitOfWork.Specializations.GetAllAsync()).ToList();
            model.ActiveClinics = (await _unitOfWork.Tenants.GetAllActiveTenantsAsync()).ToList();
            model.AvailableDoctors = (await _unitOfWork.Doctors.GetApprovedDoctorsAsync()).ToList();
            if (model.DoctorId > 0)
            {
                model.Doctor = await _unitOfWork.Doctors.GetDoctorWithDetailsAsync(model.DoctorId);
            }
            return View(model);
        }

        try
        {
            var doctor = await _unitOfWork.Doctors.GetByIdAsync(model.DoctorId);
            if (doctor == null) throw new InvalidOperationException("Doctor not found.");

            await _appointmentService.BookAppointmentAsync(new BookAppointmentDto
            {
                DoctorId = model.DoctorId,
                PatientId = patient.Id,
                AppointmentDateTime = fullDateTime,
                Notes = model.Notes,
                Fee = doctor.ConsultationFee
            });

            TempData["SuccessMessage"] = $"Your appointment with Dr. {doctor.ApplicationUser?.FullName} has been requested for {fullDateTime:f}!";
            return RedirectToAction(nameof(MyAppointments));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            model.Specializations = (await _unitOfWork.Specializations.GetAllAsync()).ToList();
            model.ActiveClinics = (await _unitOfWork.Tenants.GetAllActiveTenantsAsync()).ToList();
            model.AvailableDoctors = (await _unitOfWork.Doctors.GetApprovedDoctorsAsync()).ToList();
            model.Doctor = await _unitOfWork.Doctors.GetDoctorWithDetailsAsync(model.DoctorId);
            return View(model);
        }
    }

    public async Task<IActionResult> MyAppointments()
    {
        var patient = await GetCurrentPatientAsync();
        if (patient == null) return RedirectToAction("AccessDenied", "Account");

        var appointments = await _appointmentService.GetPatientAppointmentsAsync(patient.Id);
        return View(appointments);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelAppointment(int id, string? reason)
    {
        var patient = await GetCurrentPatientAsync();
        if (patient == null) return RedirectToAction("AccessDenied", "Account");

        var apt = await _unitOfWork.Appointments.GetByIdAsync(id);
        if (apt != null && apt.PatientId == patient.Id && apt.Status == AppointmentStatus.Pending)
        {
            await _appointmentService.CancelAppointmentAsync(id, reason ?? "Cancelled by patient");
            TempData["SuccessMessage"] = "Appointment cancelled successfully.";
        }
        return RedirectToAction(nameof(MyAppointments));
    }

    public async Task<IActionResult> MedicalRecords()
    {
        var patient = await GetCurrentPatientAsync();
        if (patient == null) return RedirectToAction("AccessDenied", "Account");

        var records = await _medicalRecordService.GetRecordsByPatientIdAsync(patient.Id);
        return View(records);
    }

    public async Task<IActionResult> Prescriptions()
    {
        var patient = await GetCurrentPatientAsync();
        if (patient == null) return RedirectToAction("AccessDenied", "Account");

        var prescriptions = await _prescriptionService.GetPrescriptionsByPatientIdAsync(patient.Id);
        return View(prescriptions);
    }

    public async Task<IActionResult> PrintPrescription(int id)
    {
        var patient = await GetCurrentPatientAsync();
        if (patient == null) return RedirectToAction("AccessDenied", "Account");

        var rx = await _prescriptionService.GetPrescriptionByIdAsync(id);
        if (rx == null || rx.PatientId != patient.Id)
        {
            return NotFound();
        }

        return View(rx);
    }
}
