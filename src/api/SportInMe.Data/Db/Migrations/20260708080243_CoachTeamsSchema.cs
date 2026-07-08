using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SportInMe.Data.Db.Migrations
{
    /// <inheritdoc />
    public partial class CoachTeamsSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "coaching_companies",
                schema: "sport",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    Website = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: true),
                    Description = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    IsPending = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_coaching_companies", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "user_relations",
                schema: "sport",
                columns: table => new
                {
                    UserForWhomId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserWhoId = table.Column<Guid>(type: "uuid", nullable: false),
                    IsTrainer = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user_relations", x => new { x.UserForWhomId, x.UserWhoId });
                    table.ForeignKey(
                        name: "FK_user_relations_users_UserForWhomId",
                        column: x => x.UserForWhomId,
                        principalSchema: "sport",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_user_relations_users_UserWhoId",
                        column: x => x.UserWhoId,
                        principalSchema: "sport",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "coaching_company_members",
                schema: "sport",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CoachingCompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    IsAdmin = table.Column<bool>(type: "boolean", nullable: false),
                    IsTrainer = table.Column<bool>(type: "boolean", nullable: false),
                    IsAthlete = table.Column<bool>(type: "boolean", nullable: false),
                    IsAthletePending = table.Column<bool>(type: "boolean", nullable: false),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: true),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: true),
                    Note = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_coaching_company_members", x => x.Id);
                    table.ForeignKey(
                        name: "FK_coaching_company_members_coaching_companies_CoachingCompany~",
                        column: x => x.CoachingCompanyId,
                        principalSchema: "sport",
                        principalTable: "coaching_companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_coaching_company_members_users_UserId",
                        column: x => x.UserId,
                        principalSchema: "sport",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_coaching_company_members_CoachingCompanyId_UserId",
                schema: "sport",
                table: "coaching_company_members",
                columns: new[] { "CoachingCompanyId", "UserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_coaching_company_members_UserId_IsAdmin",
                schema: "sport",
                table: "coaching_company_members",
                columns: new[] { "UserId", "IsAdmin" });

            migrationBuilder.CreateIndex(
                name: "IX_user_relations_UserWhoId_IsTrainer",
                schema: "sport",
                table: "user_relations",
                columns: new[] { "UserWhoId", "IsTrainer" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "coaching_company_members",
                schema: "sport");

            migrationBuilder.DropTable(
                name: "user_relations",
                schema: "sport");

            migrationBuilder.DropTable(
                name: "coaching_companies",
                schema: "sport");
        }
    }
}
