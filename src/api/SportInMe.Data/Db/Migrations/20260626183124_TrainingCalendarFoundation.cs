using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SportInMe.Data.Db.Migrations
{
    /// <inheritdoc />
    public partial class TrainingCalendarFoundation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DayTime",
                schema: "sport",
                table: "workout_sessions",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Health",
                schema: "sport",
                table: "workout_sessions",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HyperLink",
                schema: "sport",
                table: "workout_sessions",
                type: "character varying(1024)",
                maxLength: 1024,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Satisfaction",
                schema: "sport",
                table: "workout_sessions",
                type: "integer",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DayTime",
                schema: "sport",
                table: "workout_sessions");

            migrationBuilder.DropColumn(
                name: "Health",
                schema: "sport",
                table: "workout_sessions");

            migrationBuilder.DropColumn(
                name: "HyperLink",
                schema: "sport",
                table: "workout_sessions");

            migrationBuilder.DropColumn(
                name: "Satisfaction",
                schema: "sport",
                table: "workout_sessions");
        }
    }
}
