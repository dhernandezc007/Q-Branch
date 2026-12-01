using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Data;

public class SisDbContext(DbContextOptions<SisDbContext> options) : DbContext(options)
{
    public DbSet<AgentModel> Agents => Set<AgentModel>();
    public DbSet<OperationModel> Operations => Set<OperationModel>();
    public DbSet<MostWantedModel> MostWanted => Set<MostWantedModel>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Computed from LocationId, not stored.
        modelBuilder.Entity<OperationModel>().Ignore(o => o.Location);

        // Deleting an agent or target keeps the operation but clears the link.
        modelBuilder.Entity<OperationModel>()
            .HasOne(o => o.Agent).WithMany(a => a.Operations)
            .HasForeignKey(o => o.AgentId).OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<OperationModel>()
            .HasOne(o => o.Target).WithMany(t => t.Operations)
            .HasForeignKey(o => o.TargetId).OnDelete(DeleteBehavior.SetNull);

        // Seeded with targets from the Daniel Craig era films (2006–2021).
        modelBuilder.Entity<MostWantedModel>().HasData(
            new MostWantedModel { Id = 1, Name = "SPECTRE", Alias = "Special Executive for Counter-intelligence, Terrorism, Revenge and Extortion", Type = "Organization", ThreatLevel = "Extreme", Status = "Leadership Eliminated", Affiliation = "—", LastKnownLocation = "Rome, Italy / Global", Film = "Spectre; No Time to Die", Notes = "Global criminal syndicate. Umbrella over Quantum. Board wiped out by Heracles at Cuba gathering." },
            new MostWantedModel { Id = 2, Name = "Quantum", Alias = "The Organization", Type = "Organization", ThreatLevel = "Extreme", Status = "Absorbed", Affiliation = "SPECTRE", LastKnownLocation = "Bregenz, Austria", Film = "Casino Royale; Quantum of Solace", Notes = "Infiltrated MI6 and the CIA. Later revealed as a branch of SPECTRE." },
            new MostWantedModel { Id = 3, Name = "Ernst Stavro Blofeld", Alias = "Franz Oberhauser", Type = "Individual", ThreatLevel = "Extreme", Status = "Deceased", Affiliation = "SPECTRE", LastKnownLocation = "Belmarsh Prison, UK", Film = "Spectre; No Time to Die", Notes = "Head of SPECTRE. Orchestrated the deaths of Vesper Lynd, Le Chiffre and M." },
            new MostWantedModel { Id = 4, Name = "Lyutsifer Safin", Alias = "", Type = "Individual", ThreatLevel = "Extreme", Status = "Deceased", Affiliation = "Independent", LastKnownLocation = "Island between Japan and Russia", Film = "No Time to Die", Notes = "Stole Project Heracles nanobot weapon. Wiped out SPECTRE leadership." },
            new MostWantedModel { Id = 5, Name = "Raoul Silva", Alias = "Tiago Rodriguez", Type = "Individual", ThreatLevel = "Extreme", Status = "Deceased", Affiliation = "Independent", LastKnownLocation = "Skyfall Lodge, Scotland", Film = "Skyfall", Notes = "Former MI6 operative turned cyberterrorist. Attacked MI6 HQ." },
            new MostWantedModel { Id = 6, Name = "Mr. White", Alias = "", Type = "Individual", ThreatLevel = "High", Status = "Deceased", Affiliation = "Quantum / SPECTRE", LastKnownLocation = "Altaussee, Austria", Film = "Casino Royale; Quantum of Solace; Spectre", Notes = "Senior Quantum operative. Poisoned by thallium; died by suicide." },
            new MostWantedModel { Id = 7, Name = "Le Chiffre", Alias = "", Type = "Individual", ThreatLevel = "High", Status = "Deceased", Affiliation = "Quantum", LastKnownLocation = "Montenegro", Film = "Casino Royale", Notes = "Private banker to terrorists. Executed by Mr. White." },
            new MostWantedModel { Id = 8, Name = "Dominic Greene", Alias = "", Type = "Individual", ThreatLevel = "High", Status = "Deceased", Affiliation = "Quantum", LastKnownLocation = "Bolivian desert", Film = "Quantum of Solace", Notes = "Ran Greene Planet as a front to control Bolivia's water supply." },
            new MostWantedModel { Id = 9, Name = "Max Denbigh", Alias = "C", Type = "Individual", ThreatLevel = "High", Status = "Deceased", Affiliation = "SPECTRE", LastKnownLocation = "London, UK", Film = "Spectre", Notes = "Head of the Joint Intelligence Service. Pushed Nine Eyes surveillance for SPECTRE." },
            new MostWantedModel { Id = 10, Name = "Mr. Hinx", Alias = "", Type = "Individual", ThreatLevel = "High", Status = "Unknown", Affiliation = "SPECTRE", LastKnownLocation = "Train, North Africa", Film = "Spectre", Notes = "SPECTRE enforcer. Ejected from a train; body never recovered." },
            new MostWantedModel { Id = 11, Name = "Primo", Alias = "Cyclops", Type = "Individual", ThreatLevel = "Moderate", Status = "Deceased", Affiliation = "SPECTRE", LastKnownLocation = "Norway", Film = "No Time to Die", Notes = "SPECTRE assassin with a bionic eye. Later worked for Safin." },
            new MostWantedModel { Id = 12, Name = "Valdo Obruchev", Alias = "", Type = "Individual", ThreatLevel = "Moderate", Status = "Deceased", Affiliation = "Safin / SPECTRE", LastKnownLocation = "Safin's island", Film = "No Time to Die", Notes = "Rogue MI6 scientist who reprogrammed Heracles to target DNA." },
            new MostWantedModel { Id = 13, Name = "Logan Ash", Alias = "", Type = "Individual", ThreatLevel = "Moderate", Status = "Deceased", Affiliation = "Safin", LastKnownLocation = "Norway", Film = "No Time to Die", Notes = "CIA officer secretly working for Safin." },
            new MostWantedModel { Id = 14, Name = "Elvis", Alias = "", Type = "Individual", ThreatLevel = "Moderate", Status = "Unknown", Affiliation = "Quantum", LastKnownLocation = "Bolivia", Film = "Quantum of Solace", Notes = "Greene's associate. Whereabouts unknown." }
        );
    }
}
