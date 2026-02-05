using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudentPortalSystem.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddCourseScheduleToEnrollment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CourseScheduleId",
                table: "Enrollments",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Enrollments_CourseScheduleId",
                table: "Enrollments",
                column: "CourseScheduleId");

            migrationBuilder.AddForeignKey(
                name: "FK_Enrollments_CourseSchedules_CourseScheduleId",
                table: "Enrollments",
                column: "CourseScheduleId",
                principalTable: "CourseSchedules",
                principalColumn: "CourseScheduleId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Enrollments_CourseSchedules_CourseScheduleId",
                table: "Enrollments");

            migrationBuilder.DropIndex(
                name: "IX_Enrollments_CourseScheduleId",
                table: "Enrollments");

            migrationBuilder.DropColumn(
                name: "CourseScheduleId",
                table: "Enrollments");
        }
    }
}
