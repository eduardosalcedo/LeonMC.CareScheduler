namespace LeonMC.CareScheduler.Api.Models;

/// <summary>Synthetic provider/clinician record used for training exercises only.</summary>
public class Provider
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Specialty { get; set; } = string.Empty;
    public string ClinicLocation { get; set; } = string.Empty;

    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}
