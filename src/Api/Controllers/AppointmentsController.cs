using LeonMC.CareScheduler.Api.Models;
using LeonMC.CareScheduler.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace LeonMC.CareScheduler.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AppointmentsController : ControllerBase
{
    private readonly IAppointmentService _appointmentService;

    public AppointmentsController(IAppointmentService appointmentService)
    {
        _appointmentService = appointmentService;
    }

    [HttpGet("patient/{patientId:int}")]
    public async Task<ActionResult<IReadOnlyList<Appointment>>> GetForPatient(int patientId)
    {
        var appointments = await _appointmentService.GetUpcomingForPatientAsync(patientId);
        return Ok(appointments);
    }

    [HttpGet("provider/{providerId:int}")]
    public async Task<ActionResult<IReadOnlyList<Appointment>>> GetForProvider(int providerId)
    {
        var appointments = await _appointmentService.GetUpcomingForProviderAsync(providerId);
        return Ok(appointments);
    }

    [HttpPost]
    public async Task<ActionResult<Appointment>> Schedule(Appointment appointment)
    {
        try
        {
            var created = await _appointmentService.ScheduleAsync(appointment);
            return CreatedAtAction(nameof(GetForPatient), new { patientId = created.PatientId }, created);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPost("{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id)
    {
        var cancelled = await _appointmentService.CancelAsync(id);
        return cancelled ? NoContent() : NotFound();
    }
}
