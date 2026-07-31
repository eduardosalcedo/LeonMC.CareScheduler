using LeonMC.CareScheduler.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace LeonMC.CareScheduler.Api.Data;

public class CareSchedulerContext : DbContext
{
    public CareSchedulerContext(DbContextOptions<CareSchedulerContext> options) : base(options)
    {
    }

    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<Provider> Providers => Set<Provider>();
    public DbSet<Appointment> Appointments => Set<Appointment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Appointment>()
            .HasOne(a => a.Patient)
            .WithMany(p => p.Appointments)
            .HasForeignKey(a => a.PatientId);

        modelBuilder.Entity<Appointment>()
            .HasOne(a => a.Provider)
            .WithMany(p => p.Appointments)
            .HasForeignKey(a => a.ProviderId);
    }
}
