using LeonMC.CareScheduler.Api.Models;

namespace LeonMC.CareScheduler.Api.Data;

/// <summary>
/// Seeds fully synthetic sample data for training exercises.
/// No real patients, providers, or visits are represented here.
/// </summary>
public static class SeedData
{
    public static void EnsureSeeded(CareSchedulerContext context)
    {
        if (context.Patients.Any())
        {
            return;
        }

        var providers = new List<Provider>
        {
            new() { FullName = "Dr. Amara Reyes", Specialty = "Internal Medicine", ClinicLocation = "Hialeah Clinic" },
            new() { FullName = "Dr. Miguel Torres", Specialty = "Cardiology", ClinicLocation = "Westchester Clinic" },
            new() { FullName = "Dr. Priya Nair", Specialty = "Endocrinology", ClinicLocation = "Hialeah Clinic" },
        };
        context.Providers.AddRange(providers);

        var patients = new List<Patient>
        {
            new() { FirstName = "Jordan", LastName = "Alvarez", DateOfBirth = new DateOnly(1958, 3, 12), PreferredLanguage = "Spanish", PrimaryProviderName = "Dr. Amara Reyes" },
            new() { FirstName = "Sam", LastName = "Whitfield", DateOfBirth = new DateOnly(1971, 11, 2), PreferredLanguage = "English", PrimaryProviderName = "Dr. Miguel Torres" },
            new() { FirstName = "Elena", LastName = "Marsh", DateOfBirth = new DateOnly(1965, 7, 22), PreferredLanguage = "English", PrimaryProviderName = "Dr. Priya Nair" },
            new() { FirstName = "Robert", LastName = "Cho", DateOfBirth = new DateOnly(1980, 1, 30), PreferredLanguage = "English", PrimaryProviderName = "Dr. Amara Reyes" },
        };
        context.Patients.AddRange(patients);
        context.SaveChanges();

        var today = DateTime.Today;
        var appointments = new List<Appointment>
        {
            new() { PatientId = patients[0].Id, ProviderId = providers[0].Id, StartTime = today.AddDays(1).AddHours(9), EndTime = today.AddDays(1).AddHours(9).AddMinutes(30), VisitType = "Annual Physical" },
            new() { PatientId = patients[0].Id, ProviderId = providers[2].Id, StartTime = today.AddDays(5).AddHours(14), EndTime = today.AddDays(5).AddHours(14).AddMinutes(30), VisitType = "Lab Review", Status = AppointmentStatus.Confirmed },
            new() { PatientId = patients[1].Id, ProviderId = providers[1].Id, StartTime = today.AddDays(1).AddHours(10), EndTime = today.AddDays(1).AddHours(10).AddMinutes(45), VisitType = "Follow-up" },
            new() { PatientId = patients[2].Id, ProviderId = providers[2].Id, StartTime = today.AddDays(2).AddHours(13), EndTime = today.AddDays(2).AddHours(13).AddMinutes(30), VisitType = "Lab Review" },
            new() { PatientId = patients[3].Id, ProviderId = providers[0].Id, StartTime = today.AddDays(2).AddHours(9).AddMinutes(30), EndTime = today.AddDays(2).AddHours(10), VisitType = "Follow-up" },
        };
        context.Appointments.AddRange(appointments);
        context.SaveChanges();
    }
}
