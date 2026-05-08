using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HochwaertsBib.Migrations
{
    /// <inheritdoc />
    public partial class initialcreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Buchs",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Titel = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Author = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Klappentext = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ISBN = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Erscheinungsjahr = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Buchs", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "VerleihObjekts",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BuchID = table.Column<int>(type: "int", nullable: false),
                    Zustand = table.Column<int>(type: "int", nullable: false),
                    Beschädigungsgrad = table.Column<int>(type: "int", nullable: false),
                    Ausleihdatum = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VerleihObjekts", x => x.ID);
                    table.ForeignKey(
                        name: "FK_VerleihObjekts_Buchs_BuchID",
                        column: x => x.BuchID,
                        principalTable: "Buchs",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_VerleihObjekts_BuchID",
                table: "VerleihObjekts",
                column: "BuchID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "VerleihObjekts");

            migrationBuilder.DropTable(
                name: "Buchs");
        }
    }
}
