using LeonMC.CareScheduler.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace LeonMC.CareScheduler.Api.Controllers;

// TRAINING TASK (Session 4 Capstone): extend this controller with a new endpoint that
// accepts a date range and returns provider utilization, applying the code review and
// data-handling standards covered in Session 4. Remember: synthetic data only.
[ApiController]
[Route("api/[controller]")]
public class ReportsController : ControllerBase
{
    private readonly ReportingService _reportingService;

    public ReportsController(ReportingService reportingService)
    {
        _reportingService = reportingService;
    }

    [HttpGet("provider-utilization")]
    public async Task<IActionResult> GetProviderUtilization([FromQuery] DateTime start, [FromQuery] DateTime end)
    {
        if (end < start)
        {
            return BadRequest(new { message = "End date must be on or after start date." });
        }

        var summary = await _reportingService.GetProviderUtilizationAsync(start, end);
        return Ok(summary);
    }
}
