using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ShoelessJoeAPI.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddedFileIdToActivity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "FileId",
                table: "Activities",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Activities_FileId",
                table: "Activities",
                column: "FileId");

            migrationBuilder.AddForeignKey(
                name: "FK_Activities_Files_FileId",
                table: "Activities",
                column: "FileId",
                principalTable: "Files",
                principalColumn: "FileId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Activities_Files_FileId",
                table: "Activities");

            migrationBuilder.DropIndex(
                name: "IX_Activities_FileId",
                table: "Activities");

            migrationBuilder.DropColumn(
                name: "FileId",
                table: "Activities");
        }
    }
}
