using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SportInMe.Data.Db.Migrations
{
    /// <inheritdoc />
    public partial class WorkoutSessions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "workouts",
                schema: "sport");

            migrationBuilder.CreateTable(
                name: "workout_sessions",
                schema: "sport",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    CalendarId = table.Column<int>(type: "integer", nullable: false),
                    WorkoutDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    PreActivityComment = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    PostActivityComment = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    Tags = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_workout_sessions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_workout_sessions_users_UserId",
                        column: x => x.UserId,
                        principalSchema: "sport",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "workout_activity_items",
                schema: "sport",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    WorkoutSessionId = table.Column<Guid>(type: "uuid", nullable: false),
                    SortOrder = table.Column<int>(type: "integer", nullable: false),
                    ActivityId = table.Column<int>(type: "integer", nullable: false),
                    PlaceTitle = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    ValuePlanMeters = table.Column<long>(type: "bigint", nullable: false),
                    ValueFactMeters = table.Column<long>(type: "bigint", nullable: false),
                    DurationPlanSeconds = table.Column<int>(type: "integer", nullable: false),
                    DurationFactSeconds = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_workout_activity_items", x => x.Id);
                    table.ForeignKey(
                        name: "FK_workout_activity_items_activities_ActivityId",
                        column: x => x.ActivityId,
                        principalSchema: "sport",
                        principalTable: "activities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_workout_activity_items_workout_sessions_WorkoutSessionId",
                        column: x => x.WorkoutSessionId,
                        principalSchema: "sport",
                        principalTable: "workout_sessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                schema: "sport",
                table: "activities",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Description", "IconUrl", "Name" },
                values: new object[] { "Running", "/activities/Run.png", "Run" });

            migrationBuilder.UpdateData(
                schema: "sport",
                table: "activities",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Description", "IconUrl", "Name" },
                values: new object[] { "Cycling", "/activities/Bike.png", "Bike" });

            migrationBuilder.UpdateData(
                schema: "sport",
                table: "activities",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Description", "IconUrl", "Name" },
                values: new object[] { "Swimming", "/activities/Swim.png", "Swim" });

            migrationBuilder.UpdateData(
                schema: "sport",
                table: "activities",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Description", "IconUrl", "Name" },
                values: new object[] { "Gym training", "/activities/Gym.png", "Gym" });

            migrationBuilder.UpdateData(
                schema: "sport",
                table: "activities",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Description", "IconUrl" },
                values: new object[] { "Yoga", "/activities/Yoga.png" });

            migrationBuilder.UpdateData(
                schema: "sport",
                table: "activities",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Description", "IconUrl", "Name" },
                values: new object[] { "Nordic walking", "/activities/NordicWalking.png", "NordicWalking" });

            migrationBuilder.UpdateData(
                schema: "sport",
                table: "activities",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Description", "IconUrl", "Name" },
                values: new object[] { "Pilates", "/activities/Pilates.png", "Pilates" });

            migrationBuilder.UpdateData(
                schema: "sport",
                table: "activities",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Description", "IconUrl", "Name" },
                values: new object[] { "Rest day", "/activities/Rest.png", "Rest" });

            migrationBuilder.UpdateData(
                schema: "sport",
                table: "activities",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Description", "IconUrl", "Name" },
                values: new object[] { "Skiing", "/activities/Ski.png", "Ski" });

            migrationBuilder.UpdateData(
                schema: "sport",
                table: "activities",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Description", "IconUrl", "Name" },
                values: new object[] { "Cross-country skiing", "/activities/Skiing.png", "Skiing" });

            migrationBuilder.InsertData(
                schema: "sport",
                table: "activities",
                columns: new[] { "Id", "Description", "IconUrl", "Name" },
                values: new object[,]
                {
                    { 11, "Horse riding", "/activities/Equestrian.png", "Equestrian" },
                    { 12, "Team sports", "/activities/GameSport.png", "GameSport" },
                    { 13, "Physiotherapy", "/activities/Physiotherapy.png", "Physiotherapy" },
                    { 14, "Stretching", "/activities/Stratching.png", "Stratching" },
                    { 15, "Boxing", "/activities/Boxing.png", "Boxing" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_workout_activity_items_ActivityId",
                schema: "sport",
                table: "workout_activity_items",
                column: "ActivityId");

            migrationBuilder.CreateIndex(
                name: "IX_workout_activity_items_WorkoutSessionId_SortOrder",
                schema: "sport",
                table: "workout_activity_items",
                columns: new[] { "WorkoutSessionId", "SortOrder" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_workout_sessions_UserId_WorkoutDate",
                schema: "sport",
                table: "workout_sessions",
                columns: new[] { "UserId", "WorkoutDate" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "workout_activity_items",
                schema: "sport");

            migrationBuilder.DropTable(
                name: "workout_sessions",
                schema: "sport");

            migrationBuilder.DeleteData(
                schema: "sport",
                table: "activities",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                schema: "sport",
                table: "activities",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                schema: "sport",
                table: "activities",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                schema: "sport",
                table: "activities",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                schema: "sport",
                table: "activities",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.CreateTable(
                name: "workouts",
                schema: "sport",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ActivityId = table.Column<int>(type: "integer", nullable: false),
                    AppUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Date = table.Column<DateOnly>(type: "date", nullable: false),
                    DurationMinutes = table.Column<int>(type: "integer", nullable: false),
                    Notes = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_workouts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_workouts_activities_ActivityId",
                        column: x => x.ActivityId,
                        principalSchema: "sport",
                        principalTable: "activities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_workouts_users_AppUserId",
                        column: x => x.AppUserId,
                        principalSchema: "sport",
                        principalTable: "users",
                        principalColumn: "Id");
                });

            migrationBuilder.UpdateData(
                schema: "sport",
                table: "activities",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Description", "IconUrl", "Name" },
                values: new object[] { "Outdoor or treadmill running", null, "Running" });

            migrationBuilder.UpdateData(
                schema: "sport",
                table: "activities",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Description", "IconUrl", "Name" },
                values: new object[] { "Road or mountain biking", null, "Cycling" });

            migrationBuilder.UpdateData(
                schema: "sport",
                table: "activities",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Description", "IconUrl", "Name" },
                values: new object[] { "Pool or open water swimming", null, "Swimming" });

            migrationBuilder.UpdateData(
                schema: "sport",
                table: "activities",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Description", "IconUrl", "Name" },
                values: new object[] { "Gym strength training", null, "Weightlifting" });

            migrationBuilder.UpdateData(
                schema: "sport",
                table: "activities",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Description", "IconUrl" },
                values: new object[] { "Flexibility and mindfulness", null });

            migrationBuilder.UpdateData(
                schema: "sport",
                table: "activities",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Description", "IconUrl", "Name" },
                values: new object[] { "Soccer", null, "Football" });

            migrationBuilder.UpdateData(
                schema: "sport",
                table: "activities",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Description", "IconUrl", "Name" },
                values: new object[] { "Indoor or outdoor basketball", null, "Basketball" });

            migrationBuilder.UpdateData(
                schema: "sport",
                table: "activities",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Description", "IconUrl", "Name" },
                values: new object[] { "Singles or doubles", null, "Tennis" });

            migrationBuilder.UpdateData(
                schema: "sport",
                table: "activities",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Description", "IconUrl", "Name" },
                values: new object[] { "Sparring or bag work", null, "Boxing" });

            migrationBuilder.UpdateData(
                schema: "sport",
                table: "activities",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Description", "IconUrl", "Name" },
                values: new object[] { "High-intensity functional fitness", null, "CrossFit" });

            migrationBuilder.CreateIndex(
                name: "IX_workouts_ActivityId",
                schema: "sport",
                table: "workouts",
                column: "ActivityId");

            migrationBuilder.CreateIndex(
                name: "IX_workouts_AppUserId",
                schema: "sport",
                table: "workouts",
                column: "AppUserId");

            migrationBuilder.CreateIndex(
                name: "IX_workouts_UserId_Date",
                schema: "sport",
                table: "workouts",
                columns: new[] { "UserId", "Date" });
        }
    }
}
