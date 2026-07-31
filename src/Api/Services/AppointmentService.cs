using LeonMC.CareScheduler.Api.Data;
using LeonMC.CareScheduler.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace LeonMC.CareScheduler.Api.Services;

// NOTE (training exercise): this class is intentionally left without XML doc comments
// on several methods -- Mini-Exercise 1 (Session 1) asks participants to add one.
public class AppointmentService : IAppointmentService
{
    private readonly CareSchedulerContext _context;

    public AppointmentService(CareSchedulerContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Appointment>> GetUpcomingForPatientAsync(int patientId)
    {
        var now = DateTime.Now;
        var results = await _context.Appointments
            .Include(a => a.Provider)
            .Where(a => a.PatientId == patientId && a.StartTime >= now && a.Status != AppointmentStatus.Cancelled)
            .OrderBy(a => a.StartTime)
            .ToListAsync();
        return results;
    }

    public async Task<IReadOnlyList<Appointment>> GetUpcomingForProviderAsync(int providerId)
    {
        var now = DateTime.Now;
        var results = await _context.Appointments
            .Include(a => a.Patient)
            .Where(a => a.ProviderId == providerId && a.StartTime >= now && a.Status != AppointmentStatus.Cancelled)
            .OrderBy(a => a.StartTime)
            .ToListAsync();
        return results;
    }

    // NOTE (training exercise, Session 2 - Exercise 2, Part C): the overlap check below is
    // duplicated almost verbatim in ScheduleAsync. This is a deliberately scoped refactor
    // target -- extract a single shared "IsOverlapping" comparison used by both methods.
    public async Task<bool> HasConflictAsync(int providerId, DateTime startTime, DateTime endTime, int? excludeAppointmentId = null)
    {
        var providerAppointments = await _context.Appointments
            .Where(a => a.ProviderId == providerId && a.Status != AppointmentStatus.Cancelled)
            .ToListAsync();

        foreach (var existing in providerAppointments)
        {
            if (excludeAppointmentId.HasValue && existing.Id == excludeAppointmentId.Value)
            {
                continue;
            }

            // overlap if the new range starts before the existing one ends,
            // and ends after the existing one starts
            if (startTime < existing.EndTime && endTime > existing.StartTime)
            {
                return true;
            }
        }

        return false;
    }

    public async Task<Appointment> ScheduleAsync(Appointment appointment)
    {
        var providerAppointments = await _context.Appointments
            .Where(a => a.ProviderId == appointment.ProviderId && a.Status != AppointmentStatus.Cancelled)
            .ToListAsync();

        foreach (var existing in providerAppointments)
        {
            // overlap if the new range starts before the existing one ends,
            // and ends after the existing one starts
            if (appointment.StartTime < existing.EndTime && appointment.EndTime > existing.StartTime)
            {
                throw new InvalidOperationException("Provider already has an appointment in this time window.");
            }
        }

        appointment.Status = AppointmentStatus.Scheduled;
        _context.Appointments.Add(appointment);
        await _context.SaveChangesAsync();
        return appointment;
    }

    public async Task<bool> CancelAsync(int appointmentId)
    {
        var appointment = await _context.Appointments.FindAsync(appointmentId);
        if (appointment is null)
        {
            return false;
        }

        appointment.Status = AppointmentStatus.Cancelled;
        await _context.SaveChangesAsync();
        return true;
    }
}
