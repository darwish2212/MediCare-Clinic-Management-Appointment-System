using MediCare.Core.DTOs;
using MediCare.Core.Entities;
using MediCare.Core.Interfaces;
using MediCare.Core.Interfaces.Services;

namespace MediCare.Services;

public class PrescriptionService : IPrescriptionService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly INotificationService _notificationService;

    public PrescriptionService(IUnitOfWork unitOfWork, INotificationService notificationService)
    {
        _unitOfWork = unitOfWork;
        _notificationService = notificationService;
    }

    public async Task<PrescriptionDto?> GetPrescriptionByIdAsync(int id)
    {
        var p = await _unitOfWork.Prescriptions.GetPrescriptionWithDetailsAsync(id);
        return p == null ? null : MapToDto(p);
    }

    public async Task<PrescriptionDto?> GetPrescriptionByRecordIdAsync(int medicalRecordId)
    {
        var p = await _unitOfWork.Prescriptions.GetByMedicalRecordIdAsync(medicalRecordId);
        return p == null ? null : MapToDto(p);
    }

    public async Task<IEnumerable<PrescriptionDto>> GetPrescriptionsByPatientIdAsync(int patientId)
    {
        var prescriptions = await _unitOfWork.Prescriptions.GetPrescriptionsByPatientIdAsync(patientId);
        return prescriptions.Select(MapToDto);
    }

    public async Task<IEnumerable<PrescriptionDto>> GetPrescriptionsByDoctorIdAsync(int doctorId)
    {
        var prescriptions = await _unitOfWork.Prescriptions.GetPrescriptionsByDoctorIdAsync(doctorId);
        return prescriptions.Select(MapToDto);
    }

    public async Task<PrescriptionDto> CreatePrescriptionAsync(CreatePrescriptionDto dto)
    {
        var record = await _unitOfWork.MedicalRecords.GetRecordWithDetailsAsync(dto.MedicalRecordId);
        if (record == null)
        {
            throw new InvalidOperationException("Associated medical record not found.");
        }

        var prescription = new Prescription
        {
            MedicalRecordId = dto.MedicalRecordId,
            DoctorId = dto.DoctorId,
            PatientId = dto.PatientId,
            PrescriptionDate = DateTime.UtcNow,
            Instructions = dto.Instructions,
            TenantId = record.TenantId,
            Items = dto.Items.Select(i => new PrescriptionItem
            {
                MedicineName = i.MedicineName,
                Dosage = i.Dosage,
                Frequency = i.Frequency,
                DurationDays = i.DurationDays
            }).ToList()
        };

        await _unitOfWork.Prescriptions.AddAsync(prescription);
        await _unitOfWork.CompleteAsync();

        var created = await _unitOfWork.Prescriptions.GetPrescriptionWithDetailsAsync(prescription.Id);
        var createdDto = MapToDto(created!);

        try
        {
            await _notificationService.SendPrescriptionIssuedAsync(createdDto);
        }
        catch
        {
            // Non-critical notification error
        }

        return createdDto;
    }

    private static PrescriptionDto MapToDto(Prescription p)
    {
        return new PrescriptionDto
        {
            Id = p.Id,
            MedicalRecordId = p.MedicalRecordId,
            DoctorId = p.DoctorId,
            DoctorName = p.Doctor?.ApplicationUser?.FullName ?? "Doctor",
            DoctorSpecialization = p.Doctor?.Specialization?.Name ?? "General",
            PatientId = p.PatientId,
            PatientName = p.Patient?.ApplicationUser?.FullName ?? "Patient",
            PatientBloodGroup = p.Patient?.BloodGroup,
            PatientEmergencyContact = p.Patient?.EmergencyContact,
            PrescriptionDate = p.PrescriptionDate,
            Instructions = p.Instructions,
            Items = p.Items.Select(i => new PrescriptionItemDto
            {
                Id = i.Id,
                MedicineName = i.MedicineName,
                Dosage = i.Dosage,
                Frequency = i.Frequency,
                DurationDays = i.DurationDays
            }).ToList()
        };
    }
}
