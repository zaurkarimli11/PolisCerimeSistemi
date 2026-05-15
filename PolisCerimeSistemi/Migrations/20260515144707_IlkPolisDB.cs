using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PolisCerimeSistemi.Migrations
{
    /// <inheritdoc />
    public partial class IlkPolisDB : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Cerimeler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    AvtoNomre = table.Column<string>(type: "TEXT", nullable: false),
                    SurucuAd = table.Column<string>(type: "TEXT", nullable: false),
                    SurucuSoyad = table.Column<string>(type: "TEXT", nullable: false),
                    QaydaPozuntusu = table.Column<string>(type: "TEXT", nullable: false),
                    Mebleq = table.Column<int>(type: "INTEGER", nullable: false),
                    Tarix = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Odenilib = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cerimeler", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Cerimeler");
        }
    }
}
