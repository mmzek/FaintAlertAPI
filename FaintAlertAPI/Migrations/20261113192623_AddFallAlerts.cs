using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FaintAlertAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddFallAlerts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RiskAlert_FallAlert_FallAlertId",
                table: "RiskAlert");

            migrationBuilder.DropForeignKey(
                name: "FK_RiskAlert_Users_UserId",
                table: "RiskAlert");

            migrationBuilder.DropForeignKey(
                name: "FK_UserSettings_Users_UserId",
                table: "UserSettings");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UserSettings",
                table: "UserSettings");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RiskAlert",
                table: "RiskAlert");

            migrationBuilder.DropPrimaryKey(
                name: "PK_FallAlert",
                table: "FallAlert");

            migrationBuilder.RenameTable(
                name: "UserSettings",
                newName: "UsersSettings");

            migrationBuilder.RenameTable(
                name: "RiskAlert",
                newName: "RiskAlerts");

            migrationBuilder.RenameTable(
                name: "FallAlert",
                newName: "FallAlerts");

            migrationBuilder.RenameIndex(
                name: "IX_UserSettings_UserId",
                table: "UsersSettings",
                newName: "IX_UsersSettings_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_RiskAlert_UserId",
                table: "RiskAlerts",
                newName: "IX_RiskAlerts_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_RiskAlert_FallAlertId",
                table: "RiskAlerts",
                newName: "IX_RiskAlerts_FallAlertId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UsersSettings",
                table: "UsersSettings",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RiskAlerts",
                table: "RiskAlerts",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_FallAlerts",
                table: "FallAlerts",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_RiskAlerts_FallAlerts_FallAlertId",
                table: "RiskAlerts",
                column: "FallAlertId",
                principalTable: "FallAlerts",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_RiskAlerts_Users_UserId",
                table: "RiskAlerts",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UsersSettings_Users_UserId",
                table: "UsersSettings",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RiskAlerts_FallAlerts_FallAlertId",
                table: "RiskAlerts");

            migrationBuilder.DropForeignKey(
                name: "FK_RiskAlerts_Users_UserId",
                table: "RiskAlerts");

            migrationBuilder.DropForeignKey(
                name: "FK_UsersSettings_Users_UserId",
                table: "UsersSettings");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UsersSettings",
                table: "UsersSettings");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RiskAlerts",
                table: "RiskAlerts");

            migrationBuilder.DropPrimaryKey(
                name: "PK_FallAlerts",
                table: "FallAlerts");

            migrationBuilder.RenameTable(
                name: "UsersSettings",
                newName: "UserSettings");

            migrationBuilder.RenameTable(
                name: "RiskAlerts",
                newName: "RiskAlert");

            migrationBuilder.RenameTable(
                name: "FallAlerts",
                newName: "FallAlert");

            migrationBuilder.RenameIndex(
                name: "IX_UsersSettings_UserId",
                table: "UserSettings",
                newName: "IX_UserSettings_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_RiskAlerts_UserId",
                table: "RiskAlert",
                newName: "IX_RiskAlert_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_RiskAlerts_FallAlertId",
                table: "RiskAlert",
                newName: "IX_RiskAlert_FallAlertId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserSettings",
                table: "UserSettings",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RiskAlert",
                table: "RiskAlert",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_FallAlert",
                table: "FallAlert",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_RiskAlert_FallAlert_FallAlertId",
                table: "RiskAlert",
                column: "FallAlertId",
                principalTable: "FallAlert",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_RiskAlert_Users_UserId",
                table: "RiskAlert",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserSettings_Users_UserId",
                table: "UserSettings",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
