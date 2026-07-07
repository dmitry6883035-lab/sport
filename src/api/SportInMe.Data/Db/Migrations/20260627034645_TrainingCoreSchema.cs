using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SportInMe.Data.Db.Migrations
{
    /// <inheritdoc />
    public partial class TrainingCoreSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CommentRootId",
                schema: "sport",
                table: "workout_sessions",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ActivityPlaceId",
                schema: "sport",
                table: "workout_activity_items",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "activity_places",
                schema: "sport",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ActivityId = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    SortOrder = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_activity_places", x => x.Id);
                    table.ForeignKey(
                        name: "FK_activity_places_activities_ActivityId",
                        column: x => x.ActivityId,
                        principalSchema: "sport",
                        principalTable: "activities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "comments",
                schema: "sport",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ParentId = table.Column<Guid>(type: "uuid", nullable: true),
                    RootId = table.Column<Guid>(type: "uuid", nullable: true),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Body = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    Type = table.Column<int>(type: "integer", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_comments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_comments_comments_ParentId",
                        column: x => x.ParentId,
                        principalSchema: "sport",
                        principalTable: "comments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_comments_comments_RootId",
                        column: x => x.RootId,
                        principalSchema: "sport",
                        principalTable: "comments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_comments_users_UserId",
                        column: x => x.UserId,
                        principalSchema: "sport",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "metrics",
                schema: "sport",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    ShortName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Note = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_metrics", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "zone_types",
                schema: "sport",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    ActivityId = table.Column<int>(type: "integer", nullable: false),
                    Note = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    Parameter = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_zone_types", x => x.Id);
                    table.ForeignKey(
                        name: "FK_zone_types_activities_ActivityId",
                        column: x => x.ActivityId,
                        principalSchema: "sport",
                        principalTable: "activities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "coach_notes",
                schema: "sport",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatorId = table.Column<Guid>(type: "uuid", nullable: false),
                    Start = table.Column<DateOnly>(type: "date", nullable: false),
                    End = table.Column<DateOnly>(type: "date", nullable: true),
                    CommentRootId = table.Column<Guid>(type: "uuid", nullable: true),
                    Message = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    Type = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_coach_notes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_coach_notes_comments_CommentRootId",
                        column: x => x.CommentRootId,
                        principalSchema: "sport",
                        principalTable: "comments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_coach_notes_users_CreatorId",
                        column: x => x.CreatorId,
                        principalSchema: "sport",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_coach_notes_users_UserId",
                        column: x => x.UserId,
                        principalSchema: "sport",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "stored_files",
                schema: "sport",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    StorageKey = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    CommentId = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    MimeType = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    Name = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    Extension = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    ContentLength = table.Column<long>(type: "bigint", nullable: false),
                    FileType = table.Column<int>(type: "integer", nullable: false),
                    Body = table.Column<byte[]>(type: "bytea", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_stored_files", x => x.Id);
                    table.ForeignKey(
                        name: "FK_stored_files_comments_CommentId",
                        column: x => x.CommentId,
                        principalSchema: "sport",
                        principalTable: "comments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_stored_files_users_UserId",
                        column: x => x.UserId,
                        principalSchema: "sport",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "metric_values",
                schema: "sport",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    MetricId = table.Column<int>(type: "integer", nullable: false),
                    Date = table.Column<DateOnly>(type: "date", nullable: false),
                    DayTime = table.Column<int>(type: "integer", nullable: false),
                    Value = table.Column<decimal>(type: "numeric(12,3)", precision: 12, scale: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_metric_values", x => new { x.UserId, x.MetricId, x.Date, x.DayTime });
                    table.ForeignKey(
                        name: "FK_metric_values_metrics_MetricId",
                        column: x => x.MetricId,
                        principalSchema: "sport",
                        principalTable: "metrics",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_metric_values_users_UserId",
                        column: x => x.UserId,
                        principalSchema: "sport",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "user_metrics",
                schema: "sport",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    MetricId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user_metrics", x => new { x.UserId, x.MetricId });
                    table.ForeignKey(
                        name: "FK_user_metrics_metrics_MetricId",
                        column: x => x.MetricId,
                        principalSchema: "sport",
                        principalTable: "metrics",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_user_metrics_users_UserId",
                        column: x => x.UserId,
                        principalSchema: "sport",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "zones",
                schema: "sport",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ZoneTypeId = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Note = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_zones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_zones_zone_types_ZoneTypeId",
                        column: x => x.ZoneTypeId,
                        principalSchema: "sport",
                        principalTable: "zone_types",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "device_data",
                schema: "sport",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    DeviceId = table.Column<int>(type: "integer", nullable: true),
                    ActivityId = table.Column<int>(type: "integer", nullable: true),
                    WorkoutSessionId = table.Column<Guid>(type: "uuid", nullable: true),
                    StoredFileId = table.Column<Guid>(type: "uuid", nullable: true),
                    CommentRootId = table.Column<Guid>(type: "uuid", nullable: true),
                    FileName = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    LoadTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Note = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    ActivitySport = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    DeviceFileId = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    Start = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DurationSeconds = table.Column<decimal>(type: "numeric(18,3)", precision: 18, scale: 3, nullable: true),
                    DistanceMeters = table.Column<decimal>(type: "numeric(18,3)", precision: 18, scale: 3, nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_device_data", x => x.Id);
                    table.ForeignKey(
                        name: "FK_device_data_activities_ActivityId",
                        column: x => x.ActivityId,
                        principalSchema: "sport",
                        principalTable: "activities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_device_data_comments_CommentRootId",
                        column: x => x.CommentRootId,
                        principalSchema: "sport",
                        principalTable: "comments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_device_data_stored_files_StoredFileId",
                        column: x => x.StoredFileId,
                        principalSchema: "sport",
                        principalTable: "stored_files",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_device_data_users_UserId",
                        column: x => x.UserId,
                        principalSchema: "sport",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_device_data_workout_sessions_WorkoutSessionId",
                        column: x => x.WorkoutSessionId,
                        principalSchema: "sport",
                        principalTable: "workout_sessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "user_zones",
                schema: "sport",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    ZoneId = table.Column<int>(type: "integer", nullable: false),
                    ValueMin = table.Column<decimal>(type: "numeric(12,3)", precision: 12, scale: 3, nullable: true),
                    ValueMax = table.Column<decimal>(type: "numeric(12,3)", precision: 12, scale: 3, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user_zones", x => new { x.UserId, x.ZoneId });
                    table.ForeignKey(
                        name: "FK_user_zones_users_UserId",
                        column: x => x.UserId,
                        principalSchema: "sport",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_user_zones_zones_ZoneId",
                        column: x => x.ZoneId,
                        principalSchema: "sport",
                        principalTable: "zones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "device_data_laps",
                schema: "sport",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DeviceDataId = table.Column<Guid>(type: "uuid", nullable: false),
                    StartTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    TotalTimeSeconds = table.Column<decimal>(type: "numeric(18,3)", precision: 18, scale: 3, nullable: true),
                    DistanceMeters = table.Column<decimal>(type: "numeric(18,3)", precision: 18, scale: 3, nullable: true),
                    MaximumSpeed = table.Column<decimal>(type: "numeric(18,6)", precision: 18, scale: 6, nullable: true),
                    Calories = table.Column<decimal>(type: "numeric(18,3)", precision: 18, scale: 3, nullable: true),
                    AverageHeartRateBpm = table.Column<int>(type: "integer", nullable: true),
                    MaximumHeartRateBpm = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_device_data_laps", x => x.Id);
                    table.ForeignKey(
                        name: "FK_device_data_laps_device_data_DeviceDataId",
                        column: x => x.DeviceDataId,
                        principalSchema: "sport",
                        principalTable: "device_data",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "device_data_track_points",
                schema: "sport",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DeviceDataLapId = table.Column<Guid>(type: "uuid", nullable: false),
                    Time = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LatitudeDegrees = table.Column<decimal>(type: "numeric(18,10)", precision: 18, scale: 10, nullable: true),
                    LongitudeDegrees = table.Column<decimal>(type: "numeric(18,10)", precision: 18, scale: 10, nullable: true),
                    AltitudeMeters = table.Column<decimal>(type: "numeric(18,3)", precision: 18, scale: 3, nullable: true),
                    DistanceMeters = table.Column<decimal>(type: "numeric(18,3)", precision: 18, scale: 3, nullable: true),
                    HeartRateBpm = table.Column<int>(type: "integer", nullable: true),
                    Cadence = table.Column<decimal>(type: "numeric(18,3)", precision: 18, scale: 3, nullable: true),
                    Power = table.Column<decimal>(type: "numeric(18,3)", precision: 18, scale: 3, nullable: true),
                    Speed = table.Column<decimal>(type: "numeric(18,6)", precision: 18, scale: 6, nullable: true),
                    Interval = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_device_data_track_points", x => x.Id);
                    table.ForeignKey(
                        name: "FK_device_data_track_points_device_data_laps_DeviceDataLapId",
                        column: x => x.DeviceDataLapId,
                        principalSchema: "sport",
                        principalTable: "device_data_laps",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                schema: "sport",
                table: "activity_places",
                columns: new[] { "Id", "ActivityId", "Name", "SortOrder" },
                values: new object[,]
                {
                    { 1, 1, "Street", 1 },
                    { 2, 1, "Track", 2 },
                    { 3, 2, "Road", 1 },
                    { 4, 2, "Trainer", 2 },
                    { 5, 3, "Pool", 1 },
                    { 6, 4, "Gym", 1 }
                });

            migrationBuilder.InsertData(
                schema: "sport",
                table: "metrics",
                columns: new[] { "Id", "Name", "Note", "ShortName" },
                values: new object[,]
                {
                    { 1, "Weight", "Body weight", "kg" },
                    { 2, "RestingPulse", "Resting heart rate", "bpm" },
                    { 3, "SleepHours", "Sleep duration", "h" },
                    { 4, "Wellbeing", "Subjective wellbeing", "pts" }
                });

            migrationBuilder.InsertData(
                schema: "sport",
                table: "zone_types",
                columns: new[] { "Id", "ActivityId", "Name", "Note", "Parameter" },
                values: new object[,]
                {
                    { 1, 1, "RunHeartRate", "Running heart-rate zones", 1 },
                    { 2, 2, "BikeHeartRate", "Cycling heart-rate zones", 1 },
                    { 3, 3, "SwimHeartRate", "Swimming heart-rate zones", 1 }
                });

            migrationBuilder.InsertData(
                schema: "sport",
                table: "zones",
                columns: new[] { "Id", "Name", "Note", "ZoneTypeId" },
                values: new object[,]
                {
                    { 1, "Zone1", "Very easy", 1 },
                    { 2, "Zone2", "Easy", 1 },
                    { 3, "Zone3", "Moderate", 1 },
                    { 4, "Zone4", "Hard", 1 },
                    { 5, "Zone5", "Maximum", 1 },
                    { 6, "Zone1", "Very easy", 2 },
                    { 7, "Zone2", "Easy", 2 },
                    { 8, "Zone3", "Moderate", 2 },
                    { 9, "Zone4", "Hard", 2 },
                    { 10, "Zone5", "Maximum", 2 },
                    { 11, "Zone1", "Very easy", 3 },
                    { 12, "Zone2", "Easy", 3 },
                    { 13, "Zone3", "Moderate", 3 },
                    { 14, "Zone4", "Hard", 3 },
                    { 15, "Zone5", "Maximum", 3 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_workout_sessions_CommentRootId",
                schema: "sport",
                table: "workout_sessions",
                column: "CommentRootId");

            migrationBuilder.CreateIndex(
                name: "IX_workout_activity_items_ActivityPlaceId",
                schema: "sport",
                table: "workout_activity_items",
                column: "ActivityPlaceId");

            migrationBuilder.CreateIndex(
                name: "IX_activity_places_ActivityId_Name",
                schema: "sport",
                table: "activity_places",
                columns: new[] { "ActivityId", "Name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_coach_notes_CommentRootId",
                schema: "sport",
                table: "coach_notes",
                column: "CommentRootId");

            migrationBuilder.CreateIndex(
                name: "IX_coach_notes_CreatorId",
                schema: "sport",
                table: "coach_notes",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_coach_notes_UserId_Start_End",
                schema: "sport",
                table: "coach_notes",
                columns: new[] { "UserId", "Start", "End" });

            migrationBuilder.CreateIndex(
                name: "IX_comments_ParentId",
                schema: "sport",
                table: "comments",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_comments_RootId_Date",
                schema: "sport",
                table: "comments",
                columns: new[] { "RootId", "Date" });

            migrationBuilder.CreateIndex(
                name: "IX_comments_UserId",
                schema: "sport",
                table: "comments",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_device_data_ActivityId",
                schema: "sport",
                table: "device_data",
                column: "ActivityId");

            migrationBuilder.CreateIndex(
                name: "IX_device_data_CommentRootId",
                schema: "sport",
                table: "device_data",
                column: "CommentRootId");

            migrationBuilder.CreateIndex(
                name: "IX_device_data_Status",
                schema: "sport",
                table: "device_data",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_device_data_StoredFileId",
                schema: "sport",
                table: "device_data",
                column: "StoredFileId");

            migrationBuilder.CreateIndex(
                name: "IX_device_data_UserId_LoadTime",
                schema: "sport",
                table: "device_data",
                columns: new[] { "UserId", "LoadTime" });

            migrationBuilder.CreateIndex(
                name: "IX_device_data_WorkoutSessionId",
                schema: "sport",
                table: "device_data",
                column: "WorkoutSessionId");

            migrationBuilder.CreateIndex(
                name: "IX_device_data_laps_DeviceDataId",
                schema: "sport",
                table: "device_data_laps",
                column: "DeviceDataId");

            migrationBuilder.CreateIndex(
                name: "IX_device_data_track_points_DeviceDataLapId_Time",
                schema: "sport",
                table: "device_data_track_points",
                columns: new[] { "DeviceDataLapId", "Time" });

            migrationBuilder.CreateIndex(
                name: "IX_metric_values_MetricId",
                schema: "sport",
                table: "metric_values",
                column: "MetricId");

            migrationBuilder.CreateIndex(
                name: "IX_metric_values_UserId_Date_DayTime",
                schema: "sport",
                table: "metric_values",
                columns: new[] { "UserId", "Date", "DayTime" });

            migrationBuilder.CreateIndex(
                name: "IX_stored_files_CommentId",
                schema: "sport",
                table: "stored_files",
                column: "CommentId");

            migrationBuilder.CreateIndex(
                name: "IX_stored_files_UserId",
                schema: "sport",
                table: "stored_files",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_user_metrics_MetricId",
                schema: "sport",
                table: "user_metrics",
                column: "MetricId");

            migrationBuilder.CreateIndex(
                name: "IX_user_zones_ZoneId",
                schema: "sport",
                table: "user_zones",
                column: "ZoneId");

            migrationBuilder.CreateIndex(
                name: "IX_zone_types_ActivityId",
                schema: "sport",
                table: "zone_types",
                column: "ActivityId");

            migrationBuilder.CreateIndex(
                name: "IX_zones_ZoneTypeId_Name",
                schema: "sport",
                table: "zones",
                columns: new[] { "ZoneTypeId", "Name" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_workout_activity_items_activity_places_ActivityPlaceId",
                schema: "sport",
                table: "workout_activity_items",
                column: "ActivityPlaceId",
                principalSchema: "sport",
                principalTable: "activity_places",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_workout_sessions_comments_CommentRootId",
                schema: "sport",
                table: "workout_sessions",
                column: "CommentRootId",
                principalSchema: "sport",
                principalTable: "comments",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_workout_activity_items_activity_places_ActivityPlaceId",
                schema: "sport",
                table: "workout_activity_items");

            migrationBuilder.DropForeignKey(
                name: "FK_workout_sessions_comments_CommentRootId",
                schema: "sport",
                table: "workout_sessions");

            migrationBuilder.DropTable(
                name: "activity_places",
                schema: "sport");

            migrationBuilder.DropTable(
                name: "coach_notes",
                schema: "sport");

            migrationBuilder.DropTable(
                name: "device_data_track_points",
                schema: "sport");

            migrationBuilder.DropTable(
                name: "metric_values",
                schema: "sport");

            migrationBuilder.DropTable(
                name: "user_metrics",
                schema: "sport");

            migrationBuilder.DropTable(
                name: "user_zones",
                schema: "sport");

            migrationBuilder.DropTable(
                name: "device_data_laps",
                schema: "sport");

            migrationBuilder.DropTable(
                name: "metrics",
                schema: "sport");

            migrationBuilder.DropTable(
                name: "zones",
                schema: "sport");

            migrationBuilder.DropTable(
                name: "device_data",
                schema: "sport");

            migrationBuilder.DropTable(
                name: "zone_types",
                schema: "sport");

            migrationBuilder.DropTable(
                name: "stored_files",
                schema: "sport");

            migrationBuilder.DropTable(
                name: "comments",
                schema: "sport");

            migrationBuilder.DropIndex(
                name: "IX_workout_sessions_CommentRootId",
                schema: "sport",
                table: "workout_sessions");

            migrationBuilder.DropIndex(
                name: "IX_workout_activity_items_ActivityPlaceId",
                schema: "sport",
                table: "workout_activity_items");

            migrationBuilder.DropColumn(
                name: "CommentRootId",
                schema: "sport",
                table: "workout_sessions");

            migrationBuilder.DropColumn(
                name: "ActivityPlaceId",
                schema: "sport",
                table: "workout_activity_items");
        }
    }
}
