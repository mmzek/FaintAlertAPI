using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FaintAlertAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddRriskAlert : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FallAlert",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    RiskAlertId = table.Column<Guid>(type: "uuid", nullable: false),
                    OccurredAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    IsCancelledByUser = table.Column<bool>(type: "boolean", nullable: false),
                    ContactNotifiedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FallAlert", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RiskAlert",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    FallAlertId = table.Column<Guid>(type: "uuid", nullable: true),
                    RiskLevel = table.Column<int>(type: "integer", nullable: false),
                    Rmssd = table.Column<double>(type: "double precision", nullable: false),
                    HeartRate = table.Column<int>(type: "integer", nullable: false),
                    OccurredAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RiskAlert", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RiskAlert_FallAlert_FallAlertId",
                        column: x => x.FallAlertId,
                        principalTable: "FallAlert",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RiskAlert_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RiskAlert_FallAlertId",
                table: "RiskAlert",
                column: "FallAlertId");

            migrationBuilder.CreateIndex(
                name: "IX_RiskAlert_UserId",
                table: "RiskAlert",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RiskAlert");

            migrationBuilder.DropTable(
                name: "FallAlert");
        }
    }
}
