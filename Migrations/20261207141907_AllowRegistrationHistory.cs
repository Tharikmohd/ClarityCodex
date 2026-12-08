using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Claritycodex.Migrations
{
    /// <inheritdoc />
    public partial class AllowRegistrationHistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_registrationRequests_Email",
                table: "registrationRequests");

            migrationBuilder.DropIndex(
                name: "IX_registrationRequests_Username",
                table: "registrationRequests");

            migrationBuilder.CreateIndex(
                name: "IX_registrationRequests_Email",
                table: "registrationRequests",
                column: "Email");

            migrationBuilder.CreateIndex(
                name: "IX_registrationRequests_Username",
                table: "registrationRequests",
                column: "Username");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_registrationRequests_Email",
                table: "registrationRequests");

            migrationBuilder.DropIndex(
                name: "IX_registrationRequests_Username",
                table: "registrationRequests");

            migrationBuilder.CreateIndex(
                name: "IX_registrationRequests_Email",
                table: "registrationRequests",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_registrationRequests_Username",
                table: "registrationRequests",
                column: "Username",
                unique: true);
        }
    }
}
