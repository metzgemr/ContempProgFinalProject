using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ContempProgFinalProject.Migrations
{
    /// <inheritdoc />
    public partial class UpdateSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Album", "Artist", "Genre", "Title" },
                values: new object[] { "Timeless", "Davido", "Afropop", "KANTE" });

            migrationBuilder.UpdateData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Album", "Artist", "Genre", "Title" },
                values: new object[] { "Lavender Days", "Caamp", "Alternative", "Sure Of" });

            migrationBuilder.UpdateData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Album", "Artist", "Genre", "Title" },
                values: new object[] { "Drops of Jupiter", "Train", "Pop Rock", "Drops of Jupiter" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Album", "Artist", "Genre", "Title" },
                values: new object[] { "#", "#", "#", "#" });

            migrationBuilder.UpdateData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Album", "Artist", "Genre", "Title" },
                values: new object[] { "#", "#", "#", "#" });

            migrationBuilder.UpdateData(
                table: "Songs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Album", "Artist", "Genre", "Title" },
                values: new object[] { "#", "#", "#", "#" });
        }
    }
}
