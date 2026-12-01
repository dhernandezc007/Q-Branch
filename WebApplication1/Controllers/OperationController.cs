using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers;

public class OperationController(SisDbContext db) : Controller
{
    public IActionResult Index()
    {
        return View(db.Operations.OrderBy(o => o.Id).ToList());
    }

    [HttpPost]
    public IActionResult Create(string name, string description, string agent)
    {
        if (!string.IsNullOrWhiteSpace(name))
        {
            db.Operations.Add(new OperationModel
            {
                Name = name,
                Description = description ?? "",
                Agent = agent ?? ""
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
            return View(updated);
        }

        operation.Name = updated.Name;
        operation.Description = updated.Description ?? "";
        db.SaveChanges();

        return RedirectToAction(nameof(Index));
    }
}
