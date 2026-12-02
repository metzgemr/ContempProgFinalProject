using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ContempProgFinalProject.Migrations
{
    /// <inheritdoc />
    public partial class UpdateFavoriteBreakfastSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "FavoriteBreakfasts",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Description", "MainIngredient", "Name", "Rating" },
                values: new object[]
                {
                    "A classic sweet and savory breakfast combination.",
                    "Chicken and Waffles",
                    "Fatima Kasim",
                    "5"
                });

            migrationBuilder.UpdateData(
                table: "FavoriteBreakfasts",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Description", "MainIngredient", "Name", "Rating" },
                values: new object[]
                {
                    "A warm and customizable breakfast favorite.",
                    "Pancakes",
                    "Mary Metzger",
                    "5"
                });

            migrationBuilder.UpdateData(
                table: "FavoriteBreakfasts",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Description", "MainIngredient", "Name", "Rating" },
                values: new object[]
                {
                    "A light breakfast that can be served with sweet toppings.",
                    "Crepes",
                    "Ava Beatty",
                    "5"
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "FavoriteBreakfasts",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Description", "MainIngredient", "Name", "Rating" },
                values: new object[] { "#", "#", "#", "#" });

            migrationBuilder.UpdateData(
                table: "FavoriteBreakfasts",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Description", "MainIngredient", "Name", "Rating" },
                values: new object[] { "#", "#", "#", "#" });

            migrationBuilder.UpdateData(
                table: "FavoriteBreakfasts",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Description", "MainIngredient", "Name", "Rating" },
                values: new object[] { "#", "#", "#", "#" });
        }
    }
}
