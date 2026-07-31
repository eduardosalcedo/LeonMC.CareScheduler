using LeonMC.CareScheduler.Api.Data;
using LeonMC.CareScheduler.Api.Models;
using LeonMC.CareScheduler.Api.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace LeonMC.CareScheduler.Tests.Services;

// TRAINING NOTE (Session 2, Exercise 2, Part B): this class intentionally covers only
// the read paths of AppointmentService. HasConflictAsync and the overlap-checking logic
// inside ScheduleAsync have NO coverage yet -- that's the gap participants are asked to
// close by generating tests with Claude Code, then reviewing them critically.
public class AppointmentServiceTests
{
    private static CareSchedulerContext CreateContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<CareSchedulerContext>()
            .UseInMemoryDatabase(dbName)
            .Options;
        return new CareSchedulerContext(options);
    }

    [Fact]
    public async Task GetUpcomingForPatientAsync_ReturnsOnlyFutureNonCancelledAppointments()
    {
        await using var context = CreateContext(nameof(GetUpcomingForPatientAsync_ReturnsOnlyFutureNonCancelledAppointments));
        var provider = new Provider { FullName = "Dr. Test Provider", Specialty = "Internal Medicine", ClinicLocation = "Test Clinic" };
        var patient = new Patient { FirstName = "Test", LastName = "Patient", DateOfBirth = new DateOnly(1990, 1, 1) };
        context.Providers.Add(provider);
        context.Patients.Add(patient);
        await context.SaveChangesAsync();

        context.Appointments.AddRange(
            new Appointment { PatientId = patient.Id, ProviderId = provider.Id, StartTime = DateTime.Now.AddDays(1), EndTime = DateTime.Now.AddDays(1).AddMinutes(30), Status = AppointmentStatus.Scheduled },
            new Appointment { PatientId = patient.Id, ProviderId = provider.Id, StartTime = DateTime.Now.AddDays(-1), EndTime = DateTime.Now.AddDays(-1).AddMinutes(30), Status = AppointmentStatus.Completed },
            new Appointment { PatientId = patient.Id, ProviderId = provider.Id, StartTime = DateTime.Now.AddDays(2), EndTime = DateTime.Now.AddDays(2).AddMinutes(30), Status = AppointmentStatus.Cancelled }
        );
        await context.SaveChangesAsync();

        var service = new AppointmentService(context);
        var results = await service.GetUpcomingForPatientAsync(patient.Id);

        Assert.Single(results);
        Assert.Equal(AppointmentStatus.Scheduled, results[0].Status);
    }

    [Fact]
    public async Task CancelAsync_UnknownAppointment_ReturnsFalse()
    {
        await using var context = CreateContext(nameof(CancelAsync_UnknownAppointment_ReturnsFalse));
        var service = new AppointmentService(context);

        var result = await service.CancelAsync(999);

        Assert.False(result);
    }

    [Fact]
    public async Task CancelAsync_ExistingAppointment_SetsStatusToCancelled()
    {
        await using var context = CreateContext(nameof(CancelAsync_ExistingAppointment_SetsStatusToCancelled));
        var provider = new Provider { FullName = "Dr. Test Provider", Specialty = "Internal Medicine", ClinicLocation = "Test Clinic" };
        var patient = new Patient { FirstName = "Test", LastName = "Patient", DateOfBirth = new DateOnly(1990, 1, 1) };
        context.Providers.Add(provider);
        context.Patients.Add(patient);
        await context.SaveChangesAsync();

        var appointment = new Appointment { PatientId = patient.Id, ProviderId = provider.Id, StartTime = DateTime.Now.AddDays(1), EndTime = DateTime.Now.AddDays(1).AddMinutes(30), Status = AppointmentStatus.Scheduled };
        context.Appointments.Add(appointment);
        await context.SaveChangesAsync();

        var service = new AppointmentService(context);
        var result = await service.CancelAsync(appointment.Id);

        Assert.True(result);
        Assert.Equal(AppointmentStatus.Cancelled, (await context.Appointments.FindAsync(appointment.Id))!.Status);
    }

    // TODO (Exercise 2, Part B): add coverage for HasConflictAsync and the overlap check
    // in ScheduleAsync -- including the edge cases: exact back-to-back appointments
    // (should NOT conflict), and a proposed appointment fully containing an existing one.
}
