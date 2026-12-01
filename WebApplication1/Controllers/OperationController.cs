using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers;

public class OperationController : Controller
{
    private static readonly List<OperationModel> Operations = new(); // A list of operations

    private static int _nextId = 1;

    public IActionResult Index()
    {
        return View(Operations);
    }

    [HttpPost]
    public IActionResult Create(string name, string description, string agent)
    {
        if (!string.IsNullOrWhiteSpace(name))
        {
            Operations.Add(new OperationModel
            {
                Id = _nextId++, // Increments ID
                Name = name,
                Description = description ?? "",
                Agent = agent
            });
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Delete(int id)
    {
        var operation = Operations.FirstOrDefault(x => x.Id == id);

        if (operation != null)
        {
            Operations.Remove(operation);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var operation = Operations.FirstOrDefault(x => x.Id == id);

        if (operation == null)
        {
            return NotFound();
        }

        return View(operation);
    }

    [HttpPost]
    public IActionResult Edit(OperationModel updated)
    {
        var operation = Operations.FirstOrDefault(x => x.Id == updated.Id);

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

        return RedirectToAction(nameof(Index));
    }
}