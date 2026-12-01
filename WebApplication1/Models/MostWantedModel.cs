namespace WebApplication1.Models;

public class MostWantedModel
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Alias { get; set; } = "";

    // "Individual" or "Organization"
    public string Type { get; set; } = "Individual";

    // "Extreme", "High", "Moderate"
    public string ThreatLevel { get; set; } = "High";

    // e.g. "At Large", "Deceased", "In Custody", "Unknown", "Dismantled"
    public string Status { get; set; } = "At Large";

    public string Affiliation { get; set; } = "";
    public string LastKnownLocation { get; set; } = "";
    public string Film { get; set; } = "";
    public string Notes { get; set; } = "";

    public List<OperationModel> Operations { get; set; } = new();
}
