using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ShoelessJoeAPI.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddedUserRoleIdToActivity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "UserRoleId",
                table: "Activities",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Activities_UserRoleId",
                table: "Activities",
                column: "UserRoleId");

            migrationBuilder.AddForeignKey(
                name: "FK_Activities_UserRoles_UserRoleId",
                table: "Activities",
                column: "UserRoleId",
                principalTable: "UserRoles",
                principalColumn: "UserRoleId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Activities_UserRoles_UserRoleId",
                table: "Activities");

            migrationBuilder.DropIndex(
                name: "IX_Activities_UserRoleId",
                table: "Activities");

            migrationBuilder.DropColumn(
                name: "UserRoleId",
                table: "Activities");
        }
    }
}
