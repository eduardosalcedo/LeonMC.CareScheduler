using LeonMC.CareScheduler.Api.Models;

namespace LeonMC.CareScheduler.Api.Services;

public interface IAppointmentService
{
    Task<IReadOnlyList<Appointment>> GetUpcomingForPatientAsync(int patientId);
    Task<IReadOnlyList<Appointment>> GetUpcomingForProviderAsync(int providerId);
    Task<bool> HasConflictAsync(int providerId, DateTime startTime, DateTime endTime, int? excludeAppointmentId = null);
    Task<Appointment> ScheduleAsync(Appointment appointment);
    Task<bool> CancelAsync(int appointmentId);
}
