using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Claritycodex.Migrations
{
    /// <inheritdoc />
    public partial class stafftable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_staff_user_UserId",
                table: "staff");

            migrationBuilder.DropIndex(
                name: "IX_staff_UserId",
                table: "staff");

            migrationBuilder.CreateIndex(
                name: "IX_staff_UserId",
                table: "staff",
                column: "UserId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_staff_user_UserId",
                table: "staff",
                column: "UserId",
                principalTable: "user",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_staff_user_UserId",
                table: "staff");

            migrationBuilder.DropIndex(
                name: "IX_staff_UserId",
                table: "staff");

            migrationBuilder.CreateIndex(
                name: "IX_staff_UserId",
                table: "staff",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_staff_user_UserId",
                table: "staff",
                column: "UserId",
                principalTable: "user",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
