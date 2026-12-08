using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Claritycodex.Migrations
{
    /// <inheritdoc />
    public partial class attendanceupdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "id",
                table: "attendance",
                newName: "Id");

            migrationBuilder.AlterColumn<int>(
                name: "Status",
                table: "attendance",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<DateTime>(
                name: "MarkedAt",
                table: "attendance",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Remarks",
                table: "attendance",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_attendance_StudentId",
                table: "attendance",
                column: "StudentId");

            migrationBuilder.AddForeignKey(
                name: "FK_attendance_student_StudentId",
                table: "attendance",
                column: "StudentId",
                principalTable: "student",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_attendance_student_StudentId",
                table: "attendance");

            migrationBuilder.DropIndex(
                name: "IX_attendance_StudentId",
                table: "attendance");

            migrationBuilder.DropColumn(
                name: "MarkedAt",
                table: "attendance");

            migrationBuilder.DropColumn(
                name: "Remarks",
                table: "attendance");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "attendance",
                newName: "id");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "attendance",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .Annotation("MySql:CharSet", "utf8mb4");
        }
    }
}
