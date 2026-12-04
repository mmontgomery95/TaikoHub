using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace IT3047FinalProject.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TaikoGroups",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    City = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    State = table.Column<string>(type: "nvarchar(2)", maxLength: 2, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Website = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ContactEmail = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ContactPhone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaikoGroups", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "TaikoGroups",
                columns: new[] { "Id", "City", "ContactEmail", "ContactPhone", "Description", "Name", "State", "Website" },
                values: new object[,]
                {
                    { 1, "Cincinnati", "info@cincinnatidaytontaiko.org", null, "A community of taiko enthusiasts in the Cincinnati Dayton area.", "Cincinnati Dayton Taiko", "OH", null },
                    { 2, "Seattle", "info@seattlekokontaiko.org", null, "A community group dedicated to the art of taiko drumming in Seattle.", "Seattle Kokon Taiko", "WA", null },
                    { 3, "San Jose", "info@sanjosetaiko.org", null, "A long-running professional ensemble in San Jose.", "San Jose Taiko", "CA", "https://taiko.org/" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TaikoGroups");
        }
    }
}
