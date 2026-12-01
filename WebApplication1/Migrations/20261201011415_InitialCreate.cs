using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WebApplication1.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Agents",
                columns: table => new
                {
                    Id = table.Column<string>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Nationality = table.Column<string>(type: "TEXT", nullable: false),
                    Organization = table.Column<string>(type: "TEXT", nullable: false),
                    Status = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Agents", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MostWanted",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Alias = table.Column<string>(type: "TEXT", nullable: false),
                    Type = table.Column<string>(type: "TEXT", nullable: false),
                    ThreatLevel = table.Column<string>(type: "TEXT", nullable: false),
                    Status = table.Column<string>(type: "TEXT", nullable: false),
                    Affiliation = table.Column<string>(type: "TEXT", nullable: false),
                    LastKnownLocation = table.Column<string>(type: "TEXT", nullable: false),
                    Film = table.Column<string>(type: "TEXT", nullable: false),
                    Notes = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MostWanted", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Operations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: false),
                    Agent = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Operations", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "MostWanted",
                columns: new[] { "Id", "Affiliation", "Alias", "Film", "LastKnownLocation", "Name", "Notes", "Status", "ThreatLevel", "Type" },
                values: new object[,]
                {
                    { 1, "—", "Special Executive for Counter-intelligence, Terrorism, Revenge and Extortion", "Spectre; No Time to Die", "Rome, Italy / Global", "SPECTRE", "Global criminal syndicate. Umbrella over Quantum. Board wiped out by Heracles at Cuba gathering.", "Leadership Eliminated", "Extreme", "Organization" },
                    { 2, "SPECTRE", "The Organization", "Casino Royale; Quantum of Solace", "Bregenz, Austria", "Quantum", "Infiltrated MI6 and the CIA. Later revealed as a branch of SPECTRE.", "Absorbed", "Extreme", "Organization" },
                    { 3, "SPECTRE", "Franz Oberhauser", "Spectre; No Time to Die", "Belmarsh Prison, UK", "Ernst Stavro Blofeld", "Head of SPECTRE. Orchestrated the deaths of Vesper Lynd, Le Chiffre and M.", "Deceased", "Extreme", "Individual" },
                    { 4, "Independent", "", "No Time to Die", "Island between Japan and Russia", "Lyutsifer Safin", "Stole Project Heracles nanobot weapon. Wiped out SPECTRE leadership.", "Deceased", "Extreme", "Individual" },
                    { 5, "Independent", "Tiago Rodriguez", "Skyfall", "Skyfall Lodge, Scotland", "Raoul Silva", "Former MI6 operative turned cyberterrorist. Attacked MI6 HQ.", "Deceased", "Extreme", "Individual" },
                    { 6, "Quantum / SPECTRE", "", "Casino Royale; Quantum of Solace; Spectre", "Altaussee, Austria", "Mr. White", "Senior Quantum operative. Poisoned by thallium; died by suicide.", "Deceased", "High", "Individual" },
                    { 7, "Quantum", "", "Casino Royale", "Montenegro", "Le Chiffre", "Private banker to terrorists. Executed by Mr. White.", "Deceased", "High", "Individual" },
                    { 8, "Quantum", "", "Quantum of Solace", "Bolivian desert", "Dominic Greene", "Ran Greene Planet as a front to control Bolivia's water supply.", "Deceased", "High", "Individual" },
                    { 9, "SPECTRE", "C", "Spectre", "London, UK", "Max Denbigh", "Head of the Joint Intelligence Service. Pushed Nine Eyes surveillance for SPECTRE.", "Deceased", "High", "Individual" },
                    { 10, "SPECTRE", "", "Spectre", "Train, North Africa", "Mr. Hinx", "SPECTRE enforcer. Ejected from a train; body never recovered.", "Unknown", "High", "Individual" },
                    { 11, "SPECTRE", "Cyclops", "No Time to Die", "Norway", "Primo", "SPECTRE assassin with a bionic eye. Later worked for Safin.", "Deceased", "Moderate", "Individual" },
                    { 12, "Safin / SPECTRE", "", "No Time to Die", "Safin's island", "Valdo Obruchev", "Rogue MI6 scientist who reprogrammed Heracles to target DNA.", "Deceased", "Moderate", "Individual" },
                    { 13, "Safin", "", "No Time to Die", "Norway", "Logan Ash", "CIA officer secretly working for Safin.", "Deceased", "Moderate", "Individual" },
                    { 14, "Quantum", "", "Quantum of Solace", "Bolivia", "Elvis", "Greene's associate. Whereabouts unknown.", "Unknown", "Moderate", "Individual" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Agents");

            migrationBuilder.DropTable(
                name: "MostWanted");

            migrationBuilder.DropTable(
                name: "Operations");
        }
    }
}
