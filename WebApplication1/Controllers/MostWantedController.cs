using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers;

public class MostWantedController(SisDbContext db) : Controller
{
    public IActionResult Index(string? type)
    {
        var results = db.MostWanted.Include(t => t.Operations).AsQueryable();

        if (!string.IsNullOrWhiteSpace(type))
        {
            results = results.Where(t => t.Type == type);
        }

        ViewData["Filter"] = type ?? "";
        return View(results.OrderBy(t => t.Id).ToList());
    }

    [HttpPost]
    public IActionResult Create(MostWantedModel target)
    {
        if (!string.IsNullOrWhiteSpace(target.Name))
        {
            target.Id = 0; // let the database assign it
            Normalize(target);
            db.MostWanted.Add(target);
            db.SaveChanges();
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var target = db.MostWanted.Find(id);
        return target == null ? NotFound() : View(target);
    }

    [HttpPost]
    public IActionResult Edit(MostWantedModel updated)
    {
        var target = db.MostWanted.Find(updated.Id);

        if (target == null)
        {
            return NotFound();
        }

        if (string.IsNullOrWhiteSpace(updated.Name))
        {
            ModelState.AddModelError(nameof(updated.Name), "Name is required.");
            return View(updated);
        }

        Normalize(updated);
        target.Name = updated.Name;
        target.Alias = updated.Alias;
        target.Type = updated.Type;
        target.ThreatLevel = updated.ThreatLevel;
        target.Status = updated.Status;
        target.Affiliation = updated.Affiliation;
        target.LastKnownLocation = updated.LastKnownLocation;
        target.Film = updated.Film;
        target.Notes = updated.Notes;
        db.SaveChanges();

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Delete(int id)
    {
        var target = db.MostWanted.Find(id);

        if (target != null)
        {
            db.MostWanted.Remove(target);
            db.SaveChanges();
        }

        return RedirectToAction(nameof(Index));
    }

    private static void Normalize(MostWantedModel t)
    {
        t.Alias ??= "";
        t.Type = string.IsNullOrWhiteSpace(t.Type) ? "Individual" : t.Type;
        t.ThreatLevel = string.IsNullOrWhiteSpace(t.ThreatLevel) ? "High" : t.ThreatLevel;
        t.Status = string.IsNullOrWhiteSpace(t.Status) ? "At Large" : t.Status;
        t.Affiliation ??= "";
        t.LastKnownLocation ??= "";
        t.Film ??= "";
        t.Notes ??= "";
    }
}
