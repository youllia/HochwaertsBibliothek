using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HochwaertsBib.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Mahung1",
                table: "VerleihObjekts",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Mahung2",
                table: "VerleihObjekts",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Mahung3",
                table: "VerleihObjekts",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Mahung1",
                table: "VerleihObjekts");

            migrationBuilder.DropColumn(
                name: "Mahung2",
                table: "VerleihObjekts");

            migrationBuilder.DropColumn(
                name: "Mahung3",
                table: "VerleihObjekts");
        }
    }
}
