using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers;

public class MostWantedController : Controller
{
    private static int _nextId = 1;

    // Seeded with targets from the Daniel Craig era films (2006–2021).
    private static readonly List<MostWantedModel> Targets = new()
    {
        new() { Id = _nextId++, Name = "SPECTRE", Alias = "Special Executive for Counter-intelligence, Terrorism, Revenge and Extortion", Type = "Organization", ThreatLevel = "Extreme", Status = "Leadership Eliminated", Affiliation = "—", LastKnownLocation = "Rome, Italy / Global", Film = "Spectre; No Time to Die", Notes = "Global criminal syndicate. Umbrella over Quantum. Board wiped out by Heracles at Cuba gathering." },
        new() { Id = _nextId++, Name = "Quantum", Alias = "The Organization", Type = "Organization", ThreatLevel = "Extreme", Status = "Absorbed", Affiliation = "SPECTRE", LastKnownLocation = "Bregenz, Austria", Film = "Casino Royale; Quantum of Solace", Notes = "Infiltrated MI6 and the CIA. Later revealed as a branch of SPECTRE." },
        new() { Id = _nextId++, Name = "Ernst Stavro Blofeld", Alias = "Franz Oberhauser", Type = "Individual", ThreatLevel = "Extreme", Status = "Deceased", Affiliation = "SPECTRE", LastKnownLocation = "Belmarsh Prison, UK", Film = "Spectre; No Time to Die", Notes = "Head of SPECTRE. Orchestrated the deaths of Vesper Lynd, Le Chiffre and M." },
        new() { Id = _nextId++, Name = "Lyutsifer Safin", Alias = "", Type = "Individual", ThreatLevel = "Extreme", Status = "Deceased", Affiliation = "Independent", LastKnownLocation = "Island between Japan and Russia", Film = "No Time to Die", Notes = "Stole Project Heracles nanobot weapon. Wiped out SPECTRE leadership." },
        new() { Id = _nextId++, Name = "Raoul Silva", Alias = "Tiago Rodriguez", Type = "Individual", ThreatLevel = "Extreme", Status = "Deceased", Affiliation = "Independent", LastKnownLocation = "Skyfall Lodge, Scotland", Film = "Skyfall", Notes = "Former MI6 operative turned cyberterrorist. Attacked MI6 HQ." },
        new() { Id = _nextId++, Name = "Mr. White", Alias = "", Type = "Individual", ThreatLevel = "High", Status = "Deceased", Affiliation = "Quantum / SPECTRE", LastKnownLocation = "Altaussee, Austria", Film = "Casino Royale; Quantum of Solace; Spectre", Notes = "Senior Quantum operative. Poisoned by thallium; died by suicide." },
        new() { Id = _nextId++, Name = "Le Chiffre", Alias = "", Type = "Individual", ThreatLevel = "High", Status = "Deceased", Affiliation = "Quantum", LastKnownLocation = "Montenegro", Film = "Casino Royale", Notes = "Private banker to terrorists. Executed by Mr. White." },
        new() { Id = _nextId++, Name = "Dominic Greene", Alias = "", Type = "Individual", ThreatLevel = "High", Status = "Deceased", Affiliation = "Quantum", LastKnownLocation = "Bolivian desert", Film = "Quantum of Solace", Notes = "Ran Greene Planet as a front to control Bolivia's water supply." },
        new() { Id = _nextId++, Name = "Max Denbigh", Alias = "C", Type = "Individual", ThreatLevel = "High", Status = "Deceased", Affiliation = "SPECTRE", LastKnownLocation = "London, UK", Film = "Spectre", Notes = "Head of the Joint Intelligence Service. Pushed Nine Eyes surveillance for SPECTRE." },
        new() { Id = _nextId++, Name = "Mr. Hinx", Alias = "", Type = "Individual", ThreatLevel = "High", Status = "Unknown", Affiliation = "SPECTRE", LastKnownLocation = "Train, North Africa", Film = "Spectre", Notes = "SPECTRE enforcer. Ejected from a train; body never recovered." },
        new() { Id = _nextId++, Name = "Primo", Alias = "Cyclops", Type = "Individual", ThreatLevel = "Moderate", Status = "Deceased", Affiliation = "SPECTRE", LastKnownLocation = "Norway", Film = "No Time to Die", Notes = "SPECTRE assassin with a bionic eye. Later worked for Safin." },
        new() { Id = _nextId++, Name = "Valdo Obruchev", Alias = "", Type = "Individual", ThreatLevel = "Moderate", Status = "Deceased", Affiliation = "Safin / SPECTRE", LastKnownLocation = "Safin's island", Film = "No Time to Die", Notes = "Rogue MI6 scientist who reprogrammed Heracles to target DNA." },
        new() { Id = _nextId++, Name = "Logan Ash", Alias = "", Type = "Individual", ThreatLevel = "Moderate", Status = "Deceased", Affiliation = "Safin", LastKnownLocation = "Norway", Film = "No Time to Die", Notes = "CIA officer secretly working for Safin." },
        new() { Id = _nextId++, Name = "Elvis", Alias = "", Type = "Individual", ThreatLevel = "Moderate", Status = "Unknown", Affiliation = "Quantum", LastKnownLocation = "Bolivia", Film = "Quantum of Solace", Notes = "Greene's associate. Whereabouts unknown." },
    };

    public IActionResult Index(string? type)
    {
        var results = Targets.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(type))
        {
            results = results.Where(t => t.Type.Equals(type, StringComparison.OrdinalIgnoreCase));
        }

        ViewData["Filter"] = type ?? "";
        return View(results.ToList());
    }

    [HttpPost]
    public IActionResult Create(MostWantedModel target)
    {
        if (!string.IsNullOrWhiteSpace(target.Name))
        {
            target.Id = _nextId++;
            Normalize(target);
            Targets.Add(target);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var target = Targets.FirstOrDefault(x => x.Id == id);
        return target == null ? NotFound() : View(target);
    }

    [HttpPost]
    public IActionResult Edit(MostWantedModel updated)
    {
        var target = Targets.FirstOrDefault(x => x.Id == updated.Id);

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

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Delete(int id)
    {
        var target = Targets.FirstOrDefault(x => x.Id == id);

        if (target != null)
        {
            Targets.Remove(target);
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
