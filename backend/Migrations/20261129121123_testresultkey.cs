using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Claritycodex.Migrations
{
    /// <inheritdoc />
    public partial class testresultkey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1. Drop Student foreign key temporarily
            migrationBuilder.DropForeignKey(
                name: "FK_testresults_student_StudentId",
                table: "testresults");

            // 2. Drop old StudentId index
            migrationBuilder.DropIndex(
                name: "IX_testresults_StudentId",
                table: "testresults");

            // 3. Create composite unique index
            migrationBuilder.CreateIndex(
                name: "IX_testresults_StudentId_TestId",
                table: "testresults",
                columns: new[] { "StudentId", "TestId" },
                unique: true);

            // 4. Recreate Student foreign key
            migrationBuilder.AddForeignKey(
                name: "FK_testresults_student_StudentId",
                table: "testresults",
                column: "StudentId",
                principalTable: "student",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_testresults_StudentId_TestId",
                table: "testresults");

            migrationBuilder.CreateIndex(
                name: "IX_testresults_StudentId",
                table: "testresults",
                column: "StudentId");
        }
    }
}
