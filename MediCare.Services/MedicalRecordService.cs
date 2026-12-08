using MediCare.Core.DTOs;
using MediCare.Core.Entities;
using MediCare.Core.Enums;
using MediCare.Core.Interfaces;
using MediCare.Core.Interfaces.Services;

namespace MediCare.Services;

public class MedicalRecordService : IMedicalRecordService
{
    private readonly IUnitOfWork _unitOfWork;

    public MedicalRecordService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<MedicalRecordDto?> GetRecordByIdAsync(int id)
    {
        var record = await _unitOfWork.MedicalRecords.GetRecordWithDetailsAsync(id);
        return record == null ? null : MapToDto(record);
    }

    public async Task<MedicalRecordDto?> GetRecordByAppointmentIdAsync(int appointmentId)
    {
        var record = await _unitOfWork.MedicalRecords.GetByAppointmentIdAsync(appointmentId);
        return record == null ? null : MapToDto(record);
    }

    public async Task<IEnumerable<MedicalRecordDto>> GetRecordsByPatientIdAsync(int patientId)
    {
        var records = await _unitOfWork.MedicalRecords.GetRecordsByPatientIdAsync(patientId);
        return records.Select(MapToDto);
    }

    public async Task<IEnumerable<MedicalRecordDto>> GetRecordsByDoctorIdAsync(int doctorId)
    {
        var records = await _unitOfWork.MedicalRecords.GetRecordsByDoctorIdAsync(doctorId);
        return records.Select(MapToDto);
    }

    public async Task<MedicalRecordDto> CreateRecordAsync(CreateMedicalRecordDto dto)
    {
        var appointment = await _unitOfWork.Appointments.GetByIdAsync(dto.AppointmentId);
        if (appointment == null)
        {
            throw new InvalidOperationException("Appointment not found.");
        }

        var existingRecord = await _unitOfWork.MedicalRecords.GetByAppointmentIdAsync(dto.AppointmentId);
        if (existingRecord != null)
        {
            existingRecord.Symptoms = dto.Symptoms;
            existingRecord.Diagnosis = dto.Diagnosis;
            existingRecord.TreatmentNotes = dto.TreatmentNotes;
            _unitOfWork.MedicalRecords.Update(existingRecord);
            await _unitOfWork.CompleteAsync();

            var updated = await _unitOfWork.MedicalRecords.GetRecordWithDetailsAsync(existingRecord.Id);
            return MapToDto(updated!);
        }

        var record = new MedicalRecord
        {
            AppointmentId = dto.AppointmentId,
            DoctorId = dto.DoctorId,
            PatientId = dto.PatientId,
            Symptoms = dto.Symptoms,
            Diagnosis = dto.Diagnosis,
            TreatmentNotes = dto.TreatmentNotes,
            TenantId = appointment.TenantId,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.MedicalRecords.AddAsync(record);

        // Automatically mark the appointment as completed when record is created
        appointment.Status = AppointmentStatus.Completed;
        _unitOfWork.Appointments.Update(appointment);

        await _unitOfWork.CompleteAsync();

        var created = await _unitOfWork.MedicalRecords.GetRecordWithDetailsAsync(record.Id);
        return MapToDto(created!);
    }

    public async Task<AttachmentDto> AddAttachmentAsync(int medicalRecordId, string fileName, string filePath, string fileType, long fileSizeBytes)
    {
        var attachment = new RecordAttachment
        {
            MedicalRecordId = medicalRecordId,
            FileName = fileName,
            FilePath = filePath,
            FileType = fileType,
            FileSizeBytes = fileSizeBytes,
            UploadedAt = DateTime.UtcNow
        };

        var repo = _unitOfWork.Repository<RecordAttachment>();
        await repo.AddAsync(attachment);
        await _unitOfWork.CompleteAsync();

        return new AttachmentDto
        {
            Id = attachment.Id,
            FileName = attachment.FileName,
            FilePath = attachment.FilePath,
            FileType = attachment.FileType,
            FileSizeBytes = attachment.FileSizeBytes,
            UploadedAt = attachment.UploadedAt
        };
    }

    public async Task<bool> DeleteAttachmentAsync(int attachmentId)
    {
        var repo = _unitOfWork.Repository<RecordAttachment>();
        var attachment = await repo.GetByIdAsync(attachmentId);
        if (attachment == null) return false;

        repo.Remove(attachment);
        await _unitOfWork.CompleteAsync();
        return true;
    }

    private static MedicalRecordDto MapToDto(MedicalRecord m)
    {
        return new MedicalRecordDto
        {
            Id = m.Id,
            AppointmentId = m.AppointmentId,
            DoctorId = m.DoctorId,
            DoctorName = m.Doctor?.ApplicationUser?.FullName ?? "Doctor",
            SpecializationName = m.Doctor?.Specialization?.Name ?? "General",
            PatientId = m.PatientId,
            PatientName = m.Patient?.ApplicationUser?.FullName ?? "Patient",
            Symptoms = m.Symptoms,
            Diagnosis = m.Diagnosis,
            TreatmentNotes = m.TreatmentNotes,
            CreatedAt = m.CreatedAt,
            Attachments = m.Attachments.Select(a => new AttachmentDto
            {
                Id = a.Id,
                FileName = a.FileName,
                FilePath = a.FilePath,
                FileType = a.FileType,
                FileSizeBytes = a.FileSizeBytes,
                UploadedAt = a.UploadedAt
            }).ToList(),
            Prescription = m.Prescription == null ? null : new PrescriptionDto
            {
                Id = m.Prescription.Id,
                MedicalRecordId = m.Prescription.MedicalRecordId,
                DoctorId = m.Prescription.DoctorId,
                DoctorName = m.Doctor?.ApplicationUser?.FullName ?? "Doctor",
                DoctorSpecialization = m.Doctor?.Specialization?.Name ?? "General",
                PatientId = m.Prescription.PatientId,
                PatientName = m.Patient?.ApplicationUser?.FullName ?? "Patient",
                PatientBloodGroup = m.Patient?.BloodGroup,
                PatientEmergencyContact = m.Patient?.EmergencyContact,
                PrescriptionDate = m.Prescription.PrescriptionDate,
                Instructions = m.Prescription.Instructions,
                Items = m.Prescription.Items.Select(i => new PrescriptionItemDto
                {
                    Id = i.Id,
                    MedicineName = i.MedicineName,
                    Dosage = i.Dosage,
                    Frequency = i.Frequency,
                    DurationDays = i.DurationDays
                }).ToList()
            }
        };
    }
}
