using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApplication1.Migrations
{
    /// <inheritdoc />
    public partial class MissionAssignment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "Operations",
                type: "TEXT",
                nullable: false,
                defaultValue: "Planning");

            migrationBuilder.AddColumn<string>(
                name: "AgentId",
                table: "Operations",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Outcome",
                table: "Operations",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "TargetId",
                table: "Operations",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.Sql(
                "UPDATE Operations SET AgentId = Agent WHERE Agent IN (SELECT Id FROM Agents);");

            migrationBuilder.DropColumn(
                name: "Agent",
                table: "Operations");

            migrationBuilder.CreateIndex(
                name: "IX_Operations_AgentId",
                table: "Operations",
                column: "AgentId");

            migrationBuilder.CreateIndex(
                name: "IX_Operations_TargetId",
                table: "Operations",
                column: "TargetId");

            migrationBuilder.AddForeignKey(
                name: "FK_Operations_Agents_AgentId",
                table: "Operations",
                column: "AgentId",
                principalTable: "Agents",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Operations_MostWanted_TargetId",
                table: "Operations",
                column: "TargetId",
                principalTable: "MostWanted",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Agent",
                table: "Operations",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.Sql("UPDATE Operations SET Agent = COALESCE(AgentId, '');");

            migrationBuilder.DropForeignKey(
                name: "FK_Operations_Agents_AgentId",
                table: "Operations");

            migrationBuilder.DropForeignKey(
                name: "FK_Operations_MostWanted_TargetId",
                table: "Operations");

            migrationBuilder.DropIndex(
                name: "IX_Operations_AgentId",
                table: "Operations");

            migrationBuilder.DropIndex(
                name: "IX_Operations_TargetId",
                table: "Operations");

            migrationBuilder.DropColumn(
                name: "AgentId",
                table: "Operations");

            migrationBuilder.DropColumn(
                name: "Outcome",
                table: "Operations");

            migrationBuilder.DropColumn(
                name: "TargetId",
                table: "Operations");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "Operations");
        }
    }
}
