using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastruktura.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Knjige",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Naslov = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Autor = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Oblast = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GodinaIzdanja = table.Column<int>(type: "int", nullable: false),
                    brPrimeraka = table.Column<int>(type: "int", nullable: false),
                    dostupnoPrimeraka = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Knjige", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Knjige",
                columns: new[] { "Id", "Autor", "GodinaIzdanja", "Naslov", "Oblast", "brPrimeraka", "dostupnoPrimeraka" },
                values: new object[,]
                {
                    { 1, "Marko Marković", 2024, "C# 12 i .NET 8 u praksi", ".NET", 3, 2 },
                    { 2, "Jelena Jovanović", 2023, "ASP.NET Core Mikroservisi", ".NET", 2, 0 },
                    { 3, "Petar Petrović", 2021, "Uvod u relacione baze podataka", "Baze podataka", 4, 4 },
                    { 4, "Robert C. Martin", 2018, "Čist kod", "Softversko inženjerstvo", 5, 1 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Knjige");
        }
    }
}
