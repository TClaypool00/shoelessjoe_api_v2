using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ShoelessJoeAPI.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class RemovedUserHistoryTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DescriptionItems_UserUpdates_UserUpdateId",
                table: "DescriptionItems");

            migrationBuilder.DropTable(
                name: "UserUpdates");

            migrationBuilder.DropIndex(
                name: "IX_DescriptionItems_UserUpdateId",
                table: "DescriptionItems");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "UserUpdates",
                columns: table => new
                {
                    UserUpdateId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserUpdates", x => x.UserUpdateId);
                    table.ForeignKey(
                        name: "FK_UserUpdates_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_DescriptionItems_UserUpdateId",
                table: "DescriptionItems",
                column: "UserUpdateId");

            migrationBuilder.CreateIndex(
                name: "IX_UserUpdates_UserId",
                table: "UserUpdates",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_DescriptionItems_UserUpdates_UserUpdateId",
                table: "DescriptionItems",
                column: "UserUpdateId",
                principalTable: "UserUpdates",
                principalColumn: "UserUpdateId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
