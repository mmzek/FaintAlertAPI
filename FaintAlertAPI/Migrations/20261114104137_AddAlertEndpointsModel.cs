using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FaintAlertAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddAlertEndpointsModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RiskAlerts_FallAlerts_FallAlertId",
                table: "RiskAlerts");

            migrationBuilder.DropIndex(
                name: "IX_UsersSettings_UserId",
                table: "UsersSettings");

            migrationBuilder.AddColumn<int>(
                name: "UserResponse",
                table: "RiskAlerts",
                type: "integer",
                nullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "RiskAlertId",
                table: "FallAlerts",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.CreateIndex(
                name: "IX_UsersSettings_UserId",
                table: "UsersSettings",
                column: "UserId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_RiskAlerts_FallAlerts_FallAlertId",
                table: "RiskAlerts",
                column: "FallAlertId",
                principalTable: "FallAlerts",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RiskAlerts_FallAlerts_FallAlertId",
                table: "RiskAlerts");

            migrationBuilder.DropIndex(
                name: "IX_UsersSettings_UserId",
                table: "UsersSettings");

            migrationBuilder.DropColumn(
                name: "UserResponse",
                table: "RiskAlerts");

            migrationBuilder.AlterColumn<Guid>(
                name: "RiskAlertId",
                table: "FallAlerts",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_UsersSettings_UserId",
                table: "UsersSettings",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_RiskAlerts_FallAlerts_FallAlertId",
                table: "RiskAlerts",
                column: "FallAlertId",
                principalTable: "FallAlerts",
                principalColumn: "Id");
        }
    }
}
