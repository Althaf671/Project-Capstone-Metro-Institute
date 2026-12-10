using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Handcraft.Api.Infrastructures.Persistance.Migrations
{
    /// <inheritdoc />
    public partial class AddAttributePrevAndNewValueToTableAudit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "new_values",
                table: "audit_log",
                type: "jsonb",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "previous_values",
                table: "audit_log",
                type: "jsonb",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "new_values",
                table: "audit_log");

            migrationBuilder.DropColumn(
                name: "previous_values",
                table: "audit_log");
        }
    }
}
