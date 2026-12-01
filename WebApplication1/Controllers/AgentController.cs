using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers;

public class AgentController(SisDbContext db) : Controller
{
    [HttpGet]
    public IActionResult Create()
    {
        return View(db.Agents.Include(a => a.Operations).OrderBy(a => a.Id).ToList());
    }

    [HttpPost]
    public IActionResult Create(
        string id,
        string name,
        string nationality,
        string organization,
        string status)
    {
        if (!string.IsNullOrWhiteSpace(id) &&
            !string.IsNullOrWhiteSpace(name) &&
            !string.IsNullOrWhiteSpace(nationality) &&
            !string.IsNullOrWhiteSpace(organization) &&
            db.Agents.Find(id) == null) // agent IDs must be unique
        {
            // Accept only the two supported status values.
            if (status != "Active" && status != "Inactive")
            {
                status = "Active";
            }

            db.Agents.Add(new AgentModel
            {
                Id = id,
                Name = name,
                Nationality = nationality,
                Organization = organization,
                Status = status
            });
            db.SaveChanges();
        }

        return RedirectToAction(nameof(Create));
    }

    [HttpGet]
    public IActionResult Edit(string id)
    {
        var agent = db.Agents.Find(id);

        if (agent == null)
        {
            return NotFound();
        }

        return View(agent);
    }

    [HttpPost]
    public IActionResult Edit(AgentModel updated)
    {
        var agent = db.Agents.Find(updated.Id);

        if (agent == null)
        {
            return NotFound();
        }

        if (updated.Status != "Active" && updated.Status != "Inactive")
        {
            ModelState.AddModelError(nameof(updated.Status), "Invalid agent status.");

            return View(updated);
        }

        agent.Status = updated.Status;
        db.SaveChanges();

        return RedirectToAction(nameof(Create));
    }
}
