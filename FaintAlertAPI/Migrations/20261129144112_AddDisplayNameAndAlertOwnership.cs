using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FaintAlertAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddDisplayNameAndAlertOwnership : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_RiskAlerts_UserId",
                table: "RiskAlerts");

            migrationBuilder.DropIndex(
                name: "IX_EmergencyContacts_UserId",
                table: "EmergencyContacts");

            migrationBuilder.DropColumn(
                name: "RiskAlertId",
                table: "FallAlerts");

            migrationBuilder.RenameColumn(
                name: "isNotifyContactOnFallEnabled",
                table: "UsersSettings",
                newName: "IsNotifyContactOnFallEnabled");

            migrationBuilder.RenameColumn(
                name: "isFallDetectionEnabled",
                table: "UsersSettings",
                newName: "IsFallDetectionEnabled");

            // rename instead of drop + add, so existing names are kept
            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Users",
                newName: "DisplayName");

            // fails if an existing name is longer than 100 characters, which is intended
            migrationBuilder.AlterColumn<string>(
                name: "DisplayName",
                table: "Users",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AddColumn<Guid>(
                name: "UserId",
                table: "FallAlerts",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AlterColumn<string>(
                name: "Phone",
                table: "EmergencyContacts",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "EmergencyContacts",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "EmergencyContacts",
                type: "character varying(256)",
                maxLength: 256,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.CreateIndex(
                name: "IX_RiskAlerts_UserId_OccurredAt",
                table: "RiskAlerts",
                columns: new[] { "UserId", "OccurredAt" });

            migrationBuilder.CreateIndex(
                name: "IX_FallAlerts_UserId_OccurredAt",
                table: "FallAlerts",
                columns: new[] { "UserId", "OccurredAt" });

            migrationBuilder.CreateIndex(
                name: "IX_EmergencyContacts_UserId",
                table: "EmergencyContacts",
                column: "UserId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_FallAlerts_Users_UserId",
                table: "FallAlerts",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FallAlerts_Users_UserId",
                table: "FallAlerts");

            migrationBuilder.DropIndex(
                name: "IX_RiskAlerts_UserId_OccurredAt",
                table: "RiskAlerts");

            migrationBuilder.DropIndex(
                name: "IX_FallAlerts_UserId_OccurredAt",
                table: "FallAlerts");

            migrationBuilder.DropIndex(
                name: "IX_EmergencyContacts_UserId",
                table: "EmergencyContacts");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "FallAlerts");

            migrationBuilder.RenameColumn(
                name: "IsNotifyContactOnFallEnabled",
                table: "UsersSettings",
                newName: "isNotifyContactOnFallEnabled");

            migrationBuilder.RenameColumn(
                name: "IsFallDetectionEnabled",
                table: "UsersSettings",
                newName: "isFallDetectionEnabled");

            migrationBuilder.AlterColumn<string>(
                name: "DisplayName",
                table: "Users",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100);

            migrationBuilder.RenameColumn(
                name: "DisplayName",
                table: "Users",
                newName: "Name");

            migrationBuilder.AddColumn<Guid>(
                name: "RiskAlertId",
                table: "FallAlerts",
                type: "uuid",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Phone",
                table: "EmergencyContacts",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "EmergencyContacts",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "EmergencyContacts",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(256)",
                oldMaxLength: 256);

            migrationBuilder.CreateIndex(
                name: "IX_RiskAlerts_UserId",
                table: "RiskAlerts",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_EmergencyContacts_UserId",
                table: "EmergencyContacts",
                column: "UserId");
        }
    }
}
