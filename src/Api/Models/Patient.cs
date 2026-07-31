namespace LeonMC.CareScheduler.Api.Models;

/// <summary>
/// A synthetic patient record used for training exercises only.
/// Fields intentionally mirror a simplified roster view, not a real EHR schema.
/// </summary>
public class Patient
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateOnly DateOfBirth { get; set; }
    public string PreferredLanguage { get; set; } = "English";
    public string PrimaryProviderName { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}
