using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FaintAlertAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddRiskAlertDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<double>(
                name: "Rmssd",
                table: "RiskAlerts",
                type: "double precision",
                nullable: true,
                oldClrType: typeof(double),
                oldType: "double precision");

            migrationBuilder.AddColumn<double>(
                name: "BaselineHr",
                table: "RiskAlerts",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "PeakHr",
                table: "RiskAlerts",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Trigger",
                table: "RiskAlerts",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BaselineHr",
                table: "RiskAlerts");

            migrationBuilder.DropColumn(
                name: "PeakHr",
                table: "RiskAlerts");

            migrationBuilder.DropColumn(
                name: "Trigger",
                table: "RiskAlerts");

            migrationBuilder.AlterColumn<double>(
                name: "Rmssd",
                table: "RiskAlerts",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0,
                oldClrType: typeof(double),
                oldType: "double precision",
                oldNullable: true);
        }
    }
}
