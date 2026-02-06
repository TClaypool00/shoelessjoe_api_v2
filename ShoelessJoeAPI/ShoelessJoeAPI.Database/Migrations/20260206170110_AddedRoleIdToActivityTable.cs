using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ShoelessJoeAPI.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddedRoleIdToActivityTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "RoleId",
                table: "Activities",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Activities_RoleId",
                table: "Activities",
                column: "RoleId");

            migrationBuilder.AddForeignKey(
                name: "FK_Activities_Roles_RoleId",
                table: "Activities",
                column: "RoleId",
                principalTable: "Roles",
                principalColumn: "RoleId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Activities_Roles_RoleId",
                table: "Activities");

            migrationBuilder.DropIndex(
                name: "IX_Activities_RoleId",
                table: "Activities");

            migrationBuilder.DropColumn(
                name: "RoleId",
                table: "Activities");
        }
    }
}
