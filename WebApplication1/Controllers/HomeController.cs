using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers;

public class HomeController(SisDbContext db) : Controller
{
    // Target statuses that mean the target is still out there.
    private static readonly string[] AtLargeStatuses = ["At Large", "Escaped", "Unknown"];

    public record HomeStatus(
        int ActiveAgents,
        int OperationsUnderway,
        int HighThreatsAtLarge,
        List<OperationModel> RecentOperations);

    // GET
    public IActionResult Index()
    {
        var status = new HomeStatus(
            ActiveAgents: db.Agents.Count(a => a.Status == "Active"),
            OperationsUnderway: db.Operations.Count(o => o.Status == "Active" || o.Status == "Planning"),
            HighThreatsAtLarge: db.MostWanted.Count(t =>
                (t.ThreatLevel == "Extreme" || t.ThreatLevel == "High") && AtLargeStatuses.Contains(t.Status)),
            // No creation date on operations, so the highest Id is the most recent.
            RecentOperations: db.Operations
                .Include(o => o.Agent)
                .Include(o => o.Target)
                .OrderByDescending(o => o.Id)
                .Take(3)
                .ToList());

        return View(status);
    }
}
