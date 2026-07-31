using LeonMC.CareScheduler.Api.Data;
using LeonMC.CareScheduler.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LeonMC.CareScheduler.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PatientsController : ControllerBase
{
    private readonly CareSchedulerContext _context;

    public PatientsController(CareSchedulerContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Patient>>> GetAll()
    {
        var patients = await _context.Patients.Where(p => p.IsActive).ToListAsync();
        return Ok(patients);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Patient>> GetById(int id)
    {
        var patient = await _context.Patients.FindAsync(id);
        if (patient is null)
        {
            return NotFound();
        }
        return Ok(patient);
    }
}
