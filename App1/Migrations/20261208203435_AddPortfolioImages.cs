using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace App1.Migrations
{
    /// <inheritdoc />
    public partial class AddPortfolioImages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PortfolioImages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ImageUrl = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    PortfolioId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PortfolioImages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PortfolioImages_Portfolios_PortfolioId",
                        column: x => x.PortfolioId,
                        principalTable: "Portfolios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "PortfolioImages",
                columns: new[] { "Id", "ImageUrl", "PortfolioId" },
                values: new object[,]
                {
                    { 1, "assets/img/portfolio/portfolio-1.webp", 1 },
                    { 2, "assets/img/portfolio/portfolio-2.webp", 1 },
                    { 3, "assets/img/portfolio/portfolio-3.webp", 1 },
                    { 4, "assets/img/portfolio/portfolio-10.webp", 2 },
                    { 5, "assets/img/portfolio/portfolio-11.webp", 2 },
                    { 6, "assets/img/portfolio/portfolio-12.webp", 2 },
                    { 7, "assets/img/portfolio/portfolio-7.webp", 3 },
                    { 8, "assets/img/portfolio/portfolio-8.webp", 3 },
                    { 9, "assets/img/portfolio/portfolio-9.webp", 3 },
                    { 10, "assets/img/portfolio/portfolio-4.webp", 4 },
                    { 11, "assets/img/portfolio/portfolio-5.webp", 4 },
                    { 12, "assets/img/portfolio/portfolio-6.webp", 4 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_PortfolioImages_PortfolioId",
                table: "PortfolioImages",
                column: "PortfolioId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PortfolioImages");
        }
    }
}
