using LeonMC.CareScheduler.Api.Data;
using LeonMC.CareScheduler.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace LeonMC.CareScheduler.Api.Services;

public record ProviderUtilizationSummary(
    int ProviderId,
    string ProviderName,
    int ScheduledCount,
    int CompletedCount,
    int CancelledCount,
    int NoShowCount);

/// <summary>
/// Produces summary feeds styled after a data-lake export used to seed downstream
/// reporting tools (e.g., Tableau). This is a synthetic stand-in for that kind of
/// aggregation layer -- useful for Session 3's Codex vs. Claude Code comparison task
/// and Session 4's capstone.
/// </summary>
public class ReportingService
{
    private readonly CareSchedulerContext _context;

    public ReportingService(CareSchedulerContext context)
    {
        _context = context;
    }

    // TRAINING TASK (Session 3, Mini-Exercise 3): run this same task through both
    // Claude Code and Codex -- "add a method that returns provider utilization summaries
    // for a given date range" -- and compare the experience.
    public async Task<IReadOnlyList<ProviderUtilizationSummary>> GetProviderUtilizationAsync(DateTime rangeStart, DateTime rangeEnd)
    {
        var appointments = await _context.Appointments
            .Include(a => a.Provider)
            .Where(a => a.StartTime >= rangeStart && a.StartTime <= rangeEnd)
            .ToListAsync();

        var grouped = appointments
            .GroupBy(a => new { a.ProviderId, ProviderName = a.Provider!.FullName })
            .Select(g => new ProviderUtilizationSummary(
                g.Key.ProviderId,
                g.Key.ProviderName,
                g.Count(a => a.Status == AppointmentStatus.Scheduled || a.Status == AppointmentStatus.Confirmed),
                g.Count(a => a.Status == AppointmentStatus.Completed),
                g.Count(a => a.Status == AppointmentStatus.Cancelled),
                g.Count(a => a.Status == AppointmentStatus.NoShow)))
            .ToList();

        return grouped;
    }
}
