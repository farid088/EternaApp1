using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace App1.Migrations
{
    /// <inheritdoc />
    public partial class SeedPortfolioData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "App" },
                    { 2, "Product" },
                    { 3, "Branding" },
                    { 4, "Books" }
                });

            migrationBuilder.InsertData(
                table: "Portfolios",
                columns: new[] { "Id", "CategoryId", "Description", "Name" },
                values: new object[,]
                {
                    { 1, 1, "Lorem ipsum, dolor sit amet consectetur", "App 1" },
                    { 2, 2, "Lorem ipsum, dolor sit amet consectetur", "Product 1" },
                    { 3, 3, "Lorem ipsum, dolor sit amet consectetur", "Branding 1" },
                    { 4, 4, "Lorem ipsum, dolor sit amet consectetur", "Books 1" },
                    { 5, 1, "Lorem ipsum, dolor sit amet consectetur", "App 2" },
                    { 6, 2, "Lorem ipsum, dolor sit amet consectetur", "Product 2" },
                    { 7, 3, "Lorem ipsum, dolor sit amet consectetur", "Branding 2" },
                    { 8, 4, "Lorem ipsum, dolor sit amet consectetur", "Books 2" },
                    { 9, 1, "Lorem ipsum, dolor sit amet consectetur", "App 3" },
                    { 10, 2, "Lorem ipsum, dolor sit amet consectetur", "Product 3" },
                    { 11, 3, "Lorem ipsum, dolor sit amet consectetur", "Branding 3" },
                    { 12, 4, "Lorem ipsum, dolor sit amet consectetur", "Books 3" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Portfolios",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Portfolios",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Portfolios",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Portfolios",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Portfolios",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Portfolios",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Portfolios",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Portfolios",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Portfolios",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Portfolios",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Portfolios",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Portfolios",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 4);
        }
    }
}
