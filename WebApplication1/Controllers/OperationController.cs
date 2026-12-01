using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers;

public class OperationController(SisDbContext db) : Controller
{
    public IActionResult Index()
    {
        LoadPickLists();
        var operations = db.Operations
            .Include(o => o.Agent)
            .Include(o => o.Target)
            .OrderBy(o => o.Id)
            .ToList();
        return View(operations);
    }

    [HttpGet]
    public IActionResult Briefing(int id)
    {
        var operation = db.Operations
            .Include(o => o.Agent)
            .Include(o => o.Target)
            .FirstOrDefault(o => o.Id == id);

        return operation == null ? NotFound() : View(operation);
    }

    [HttpPost]
    public IActionResult Create(string name, string? description, string? agentId, int? targetId, string? locationId)
    {
        if (!string.IsNullOrWhiteSpace(name))
        {
            db.Operations.Add(new OperationModel
            {
                Name = name,
                Description = description ?? "",
                AgentId = ValidAgentId(agentId),
                TargetId = ValidTargetId(targetId),
                LocationId = ValidLocationId(locationId)
            });
            db.SaveChanges();
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Delete(int id)
    {
        var operation = db.Operations.Find(id);

        if (operation != null)
        {
            db.Operations.Remove(operation);
            db.SaveChanges();
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var operation = db.Operations.Find(id);

        if (operation == null)
        {
            return NotFound();
        }

        LoadPickLists();
        return View(operation);
    }

    [HttpPost]
    public IActionResult Edit(OperationModel updated)
    {
        var operation = db.Operations.Find(updated.Id);

        if (operation == null)
        {
            return NotFound();
        }

        if (string.IsNullOrWhiteSpace(updated.Name))
        {
            ModelState.AddModelError(nameof(updated.Name), "Name is required.");
            LoadPickLists();
            return View(updated);
        }

        operation.Name = updated.Name;
        operation.Description = updated.Description ?? "";
        operation.AgentId = ValidAgentId(updated.AgentId);
        operation.TargetId = ValidTargetId(updated.TargetId);
        operation.LocationId = ValidLocationId(updated.LocationId);
        operation.Status = OperationModel.Statuses.Contains(updated.Status) ? updated.Status : "Planning";
        operation.Outcome = operation.Status == "Completed" && OperationModel.Outcomes.Contains(updated.Outcome)
            ? updated.Outcome
            : "";

        // A completed operation updates the target's file with what happened to them.
        if (operation.Outcome != "" && operation.TargetId is int targetId)
        {
            var target = db.MostWanted.Find(targetId);
            if (target != null)
            {
                target.Status = operation.Outcome;
            }
        }

        db.SaveChanges();

        return RedirectToAction(nameof(Briefing), new { id = operation.Id });
    }

    private void LoadPickLists()
    {
        ViewData["Agents"] = db.Agents.OrderBy(a => a.Id).ToList();
        ViewData["Targets"] = db.MostWanted.OrderBy(t => t.Name).ToList();
    }

    private string? ValidAgentId(string? id) =>
        !string.IsNullOrWhiteSpace(id) && db.Agents.Any(a => a.Id == id) ? id : null;

    private static string ValidLocationId(string? id) =>
        MissionLocations.Find(id)?.Id ?? "";

    private int? ValidTargetId(int? id) =>
        id is int value && db.MostWanted.Any(t => t.Id == value) ? value : null;
}
