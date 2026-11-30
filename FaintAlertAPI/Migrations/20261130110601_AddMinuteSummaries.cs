using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FaintAlertAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddMinuteSummaries : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MinuteSummaries",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    MinuteStart = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    HrMedian = table.Column<int>(type: "integer", nullable: true),
                    Rmssd = table.Column<double>(type: "double precision", nullable: true),
                    RiskLevel = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MinuteSummaries", x => new { x.UserId, x.MinuteStart });
                    table.ForeignKey(
                        name: "FK_MinuteSummaries_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MinuteSummaries");
        }
    }
}
