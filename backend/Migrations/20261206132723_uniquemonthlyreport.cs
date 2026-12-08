using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Claritycodex.Migrations
{
    public partial class uniquemonthlyreport : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // First create the composite unique index
            migrationBuilder.CreateIndex(
                name: "IX_monthlyReports_StudentId_Month_Year",
                table: "monthlyReports",
                columns: new[] { "StudentId", "Month", "Year" },
                unique: true);

            // Then drop the old index
            migrationBuilder.DropIndex(
                name: "IX_monthlyReports_StudentId",
                table: "monthlyReports");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Restore the old index first
            migrationBuilder.CreateIndex(
                name: "IX_monthlyReports_StudentId",
                table: "monthlyReports",
                column: "StudentId");

            // Then remove the composite index
            migrationBuilder.DropIndex(
                name: "IX_monthlyReports_StudentId_Month_Year",
                table: "monthlyReports");
        }
    }
}