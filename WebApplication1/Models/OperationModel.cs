namespace WebApplication1.Models;

public class OperationModel
{
    public static readonly string[] Statuses = ["Planning", "Active", "Completed", "Aborted"];

    // What happened to the target when the operation completed.
    public static readonly string[] Outcomes = ["Neutralised", "In Custody", "Escaped"];

    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public string Status { get; set; } = "Planning";
    public string Outcome { get; set; } = "";

    // Id from MissionLocations.All — where the agent is deployed.
    public string LocationId { get; set; } = "";
    public MissionLocation? Location => MissionLocations.Find(LocationId);

    public string? AgentId { get; set; }
    public AgentModel? Agent { get; set; }

    public int? TargetId { get; set; }
    public MostWantedModel? Target { get; set; }
}
