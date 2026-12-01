using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers;

public class TrackingController(SisDbContext db) : Controller
{
    public record AgentPosition(
        string AgentId,
        string AgentName,
        string AgentStatus,
        string State,          // "Deployed", "En Route" or "At HQ"
        int? OperationId,
        string? OperationName,
        string? TargetName,
        string Location,
        double Lat,
        double Lng);

    public IActionResult Index()
    {
        var agents = db.Agents
            .Include(a => a.Operations).ThenInclude(o => o.Target)
            .OrderBy(a => a.Id)
            .ToList();

        var positions = agents.Select(Locate).ToList();
        return View(positions);
    }

    // An agent is where their current mission is: an Active operation first,
    // then a Planning one (en route). Otherwise they are back at headquarters.
    private static AgentPosition Locate(AgentModel agent)
    {
        var current = agent.Operations
            .Where(o => o.Location != null && (o.Status == "Active" || o.Status == "Planning"))
            .OrderBy(o => o.Status == "Active" ? 0 : 1)
            .ThenByDescending(o => o.Id)
            .FirstOrDefault();

        var location = current?.Location ?? MissionLocations.Headquarters;
        var state = current == null ? "At HQ" : current.Status == "Active" ? "Deployed" : "En Route";

        return new AgentPosition(
            agent.Id, agent.Name, agent.Status, state,
            current?.Id, current?.Name, current?.Target?.Name,
            location.Label, location.Lat, location.Lng);
    }
}
