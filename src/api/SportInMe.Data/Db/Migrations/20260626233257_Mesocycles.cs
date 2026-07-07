using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SportInMe.Data.Db.Migrations
{
    /// <inheritdoc />
    public partial class Mesocycles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "mesocycle_notations",
                schema: "sport",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_mesocycle_notations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "mesocycle_types",
                schema: "sport",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    MesocycleNotationId = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    DisplayName = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    Description = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: true),
                    Color = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_mesocycle_types", x => x.Id);
                    table.ForeignKey(
                        name: "FK_mesocycle_types_mesocycle_notations_MesocycleNotationId",
                        column: x => x.MesocycleNotationId,
                        principalSchema: "sport",
                        principalTable: "mesocycle_notations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "mesocycle_assignments",
                schema: "sport",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    MesocycleTypeId = table.Column<int>(type: "integer", nullable: false),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Note = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_mesocycle_assignments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_mesocycle_assignments_mesocycle_types_MesocycleTypeId",
                        column: x => x.MesocycleTypeId,
                        principalSchema: "sport",
                        principalTable: "mesocycle_types",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                schema: "sport",
                table: "mesocycle_notations",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Notation1" },
                    { 2, "Notation2" }
                });

            migrationBuilder.InsertData(
                schema: "sport",
                table: "mesocycle_types",
                columns: new[] { "Id", "Color", "Description", "DisplayName", "MesocycleNotationId", "Name" },
                values: new object[,]
                {
                    { 1, "#6f42c1", "Mesocycle1Description", "Установочный", 1, "Mesocycle1" },
                    { 2, "#2f95dc", "Mesocycle2Description", "Подготовительный", 1, "Mesocycle2" },
                    { 3, "#795548", "Mesocycle3Description", "Силовой", 1, "Mesocycle3" },
                    { 4, "#4caf50", "Mesocycle4Description", "Аэробный", 1, "Mesocycle4" },
                    { 5, "#ff9800", "Mesocycle5Description", "Темповой (ПАНО)", 1, "Mesocycle5" },
                    { 6, "#f44336", "Mesocycle6Description", "Интенсивный", 1, "Mesocycle6" },
                    { 7, "#009688", "Mesocycle7Description", "Специальный", 1, "Mesocycle7" },
                    { 8, "#3f51b5", "Mesocycle8Description", "Выводящий", 1, "Mesocycle8" },
                    { 9, "#8bc34a", "Mesocycle9Description", "Восстановительный", 1, "Mesocycle9" },
                    { 10, "#9e9e9e", "Mesocycle10Description", "Разгрузочный", 1, "Mesocycle10" },
                    { 11, "#607d8b", "Mesocycle2_1Description", "Переходный", 2, "Mesocycle2_1" },
                    { 12, "#2f95dc", "Mesocycle2_2Description", "Подготовительный", 2, "Mesocycle2_2" },
                    { 13, "#4caf50", "Mesocycle2_3Description", "Базовый", 2, "Mesocycle2_3" },
                    { 14, "#ff9800", "Mesocycle2_4Description", "Строительство", 2, "Mesocycle2_4" },
                    { 15, "#f44336", "Mesocycle2_5Description", "Пиковый", 2, "Mesocycle2_5" },
                    { 16, "#e91e63", "Mesocycle2_6Description", "Гоночный", 2, "Mesocycle2_6" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_mesocycle_assignments_MesocycleTypeId",
                schema: "sport",
                table: "mesocycle_assignments",
                column: "MesocycleTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_mesocycle_assignments_UserId_StartDate",
                schema: "sport",
                table: "mesocycle_assignments",
                columns: new[] { "UserId", "StartDate" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_mesocycle_types_MesocycleNotationId",
                schema: "sport",
                table: "mesocycle_types",
                column: "MesocycleNotationId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "mesocycle_assignments",
                schema: "sport");

            migrationBuilder.DropTable(
                name: "mesocycle_types",
                schema: "sport");

            migrationBuilder.DropTable(
                name: "mesocycle_notations",
                schema: "sport");
        }
    }
}
