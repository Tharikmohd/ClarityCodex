using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Claritycodex.Migrations
{
    /// <inheritdoc />
    public partial class registeraudit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ApprovedAt",
                table: "registrationRequests",
                type: "datetime(6)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ApprovedByUserId",
                table: "registrationRequests",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ApprovedRole",
                table: "registrationRequests",
                type: "varchar(10)",
                maxLength: 10,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<DateTime>(
                name: "RejectedAt",
                table: "registrationRequests",
                type: "datetime(6)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RejectedByUserId",
                table: "registrationRequests",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RejectionReason",
                table: "registrationRequests",
                type: "varchar(500)",
                maxLength: 500,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ApprovedAt",
                table: "registrationRequests");

            migrationBuilder.DropColumn(
                name: "ApprovedByUserId",
                table: "registrationRequests");

            migrationBuilder.DropColumn(
                name: "ApprovedRole",
                table: "registrationRequests");

            migrationBuilder.DropColumn(
                name: "RejectedAt",
                table: "registrationRequests");

            migrationBuilder.DropColumn(
                name: "RejectedByUserId",
                table: "registrationRequests");

            migrationBuilder.DropColumn(
                name: "RejectionReason",
                table: "registrationRequests");
        }
    }
}
