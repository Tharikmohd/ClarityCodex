using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Claritycodex.Migrations
{
    /// <inheritdoc />
    public partial class notificationkey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "IdempotencyKey",
                table: "notifications",
                type: "varchar(200)",
                maxLength: 200,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_notifications_UserId_IdempotencyKey",
                table: "notifications",
                columns: new[] { "UserId", "IdempotencyKey" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_notifications_UserId_IdempotencyKey",
                table: "notifications");

            migrationBuilder.DropColumn(
                name: "IdempotencyKey",
                table: "notifications");

            migrationBuilder.CreateIndex(
                name: "IX_notifications_UserId",
                table: "notifications",
                column: "UserId");
        }
    }
}
