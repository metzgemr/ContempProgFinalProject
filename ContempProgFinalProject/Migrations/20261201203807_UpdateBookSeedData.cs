using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ContempProgFinalProject.Migrations
{
    /// <inheritdoc />
    public partial class UpdateBookSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Author", "Genre", "PublishedYear", "Title" },
                values: new object[] { "Tom Robbins", "Literary-Fiction", "1984", "Jitterbug Perfume" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Author", "Genre", "PublishedYear", "Title" },
                values: new object[] { "Kristin Hannah", "Historical-Fiction", "2015", "The Nightingale" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Author", "Genre", "PublishedYear", "Title" },
                values: new object[] { "George Orwell", "Dystopian-Fiction", "1945", "Animal Farm" });

            migrationBuilder.UpdateData(
                table: "TeamMembers",
                keyColumn: "Id",
                keyValue: 16168,
                columns: new[] { "BirthDate", "CollegeProgram", "FullName", "YearInProgram" },
                values: new object[] { new DateTime(2005, 6, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "Software Application Development", "Ava Beatty", "Junior" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Author", "Genre", "PublishedYear", "Title" },
                values: new object[] { "#", "#", "#", "#" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Author", "Genre", "PublishedYear", "Title" },
                values: new object[] { "#", "#", "#", "#" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Author", "Genre", "PublishedYear", "Title" },
                values: new object[] { "#", "#", "#", "#" });

            migrationBuilder.UpdateData(
                table: "TeamMembers",
                keyColumn: "Id",
                keyValue: 16168,
                columns: new[] { "BirthDate", "CollegeProgram", "FullName", "YearInProgram" },
                values: new object[] { new DateTime(2000, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Not provided", "Placeholder Member 3", "Not provided" });
        }
    }
}
