using MediCare.Core.Interfaces;
using MediCare.Core.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace MediCare.Web.Controllers;

[ApiController]
[Route("api/v1")]
public class ApiController : ControllerBase
{
    private readonly IDoctorScheduleService _scheduleService;
    private readonly IUnitOfWork _unitOfWork;

    public ApiController(IDoctorScheduleService scheduleService, IUnitOfWork unitOfWork)
    {
        _scheduleService = scheduleService;
        _unitOfWork = unitOfWork;
    }

    [HttpGet("available-slots")]
    public async Task<IActionResult> GetAvailableSlots([FromQuery] int doctorId, [FromQuery] DateTime date)
    {
        if (doctorId <= 0)
        {
            return BadRequest(new { message = "Invalid doctor ID." });
        }

        var slots = await _scheduleService.GetAvailableSlotsAsync(doctorId, date);
        return Ok(slots);
    }

    [HttpGet("doctors-by-spec")]
    public async Task<IActionResult> GetDoctorsBySpecialization([FromQuery] int? specializationId, [FromQuery] int? tenantId)
    {
        var doctors = await _unitOfWork.Doctors.GetApprovedDoctorsAsync(specializationId);

        if (tenantId.HasValue)
        {
            doctors = doctors.Where(d => d.TenantId == tenantId.Value);
        }

        var result = doctors.Select(d => new
        {
            id = d.Id,
            name = d.ApplicationUser?.FullName,
            specialization = d.Specialization?.Name,
            fee = d.ConsultationFee,
            experience = d.ExperienceYears,
            tenant = d.Tenant?.Name
        });

        return Ok(result);
    }
}
