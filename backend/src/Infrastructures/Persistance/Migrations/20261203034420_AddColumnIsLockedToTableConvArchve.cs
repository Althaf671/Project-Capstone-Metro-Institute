using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Handcraft.Api.Infrastructures.Persistance.Migrations
{
    /// <inheritdoc />
    public partial class AddColumnIsLockedToTableConvArchve : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "is_locked",
                table: "conversation_archive",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "is_locked",
                table: "conversation_archive");
        }
    }
}
