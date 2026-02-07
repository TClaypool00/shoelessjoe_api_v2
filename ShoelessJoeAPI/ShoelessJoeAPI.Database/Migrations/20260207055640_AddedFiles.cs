using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ShoelessJoeAPI.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddedFiles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PurchaseMessageId",
                table: "Activities",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Files",
                columns: table => new
                {
                    FileId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    FileName = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Description = table.Column<string>(type: "varchar(5000)", maxLength: 5000, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    FileData = table.Column<byte[]>(type: "longblob", nullable: false),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    IsPrimaryPhoto = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    ShoeCollectionId = table.Column<int>(type: "int", nullable: true),
                    PurchaseMessageId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Files", x => x.FileId);
                    table.ForeignKey(
                        name: "FK_Files_PurchaseMessages_PurchaseMessageId",
                        column: x => x.PurchaseMessageId,
                        principalTable: "PurchaseMessages",
                        principalColumn: "PurchaseMessageId");
                    table.ForeignKey(
                        name: "FK_Files_ShoeCollections_ShoeCollectionId",
                        column: x => x.ShoeCollectionId,
                        principalTable: "ShoeCollections",
                        principalColumn: "ShoeCollectionId");
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_Activities_PurchaseMessageId",
                table: "Activities",
                column: "PurchaseMessageId");

            migrationBuilder.CreateIndex(
                name: "IX_Files_PurchaseMessageId",
                table: "Files",
                column: "PurchaseMessageId");

            migrationBuilder.CreateIndex(
                name: "IX_Files_ShoeCollectionId",
                table: "Files",
                column: "ShoeCollectionId");

            migrationBuilder.AddForeignKey(
                name: "FK_Activities_PurchaseMessages_PurchaseMessageId",
                table: "Activities",
                column: "PurchaseMessageId",
                principalTable: "PurchaseMessages",
                principalColumn: "PurchaseMessageId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Activities_PurchaseMessages_PurchaseMessageId",
                table: "Activities");

            migrationBuilder.DropTable(
                name: "Files");

            migrationBuilder.DropIndex(
                name: "IX_Activities_PurchaseMessageId",
                table: "Activities");

            migrationBuilder.DropColumn(
                name: "PurchaseMessageId",
                table: "Activities");
        }
    }
}
