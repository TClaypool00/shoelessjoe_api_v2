using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ShoelessJoeAPI.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class ReaddedPurchasesAndPurchaseShoes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PurchaseId",
                table: "PurchaseMessages",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PurchaseId",
                table: "Activities",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PurchaseShoeId",
                table: "Activities",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Purchases",
                columns: table => new
                {
                    PurchaseId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    BuyerId = table.Column<int>(type: "int", nullable: false),
                    DatePurchased = table.Column<DateTime>(type: "datetime(6)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Purchases", x => x.PurchaseId);
                    table.ForeignKey(
                        name: "FK_Purchases_Users_BuyerId",
                        column: x => x.BuyerId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "PurchaseShoes",
                columns: table => new
                {
                    PurchaseShoeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    PurchaseId = table.Column<int>(type: "int", nullable: false),
                    ShoeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PurchaseShoes", x => x.PurchaseShoeId);
                    table.ForeignKey(
                        name: "FK_PurchaseShoes_Purchases_PurchaseId",
                        column: x => x.PurchaseId,
                        principalTable: "Purchases",
                        principalColumn: "PurchaseId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PurchaseShoes_Shoes_ShoeId",
                        column: x => x.ShoeId,
                        principalTable: "Shoes",
                        principalColumn: "ShoeId",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseMessages_PurchaseId",
                table: "PurchaseMessages",
                column: "PurchaseId");

            migrationBuilder.CreateIndex(
                name: "IX_Activities_PurchaseId",
                table: "Activities",
                column: "PurchaseId");

            migrationBuilder.CreateIndex(
                name: "IX_Activities_PurchaseShoeId",
                table: "Activities",
                column: "PurchaseShoeId");

            migrationBuilder.CreateIndex(
                name: "IX_Purchases_BuyerId",
                table: "Purchases",
                column: "BuyerId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseShoes_PurchaseId",
                table: "PurchaseShoes",
                column: "PurchaseId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseShoes_ShoeId",
                table: "PurchaseShoes",
                column: "ShoeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Activities_PurchaseShoes_PurchaseShoeId",
                table: "Activities",
                column: "PurchaseShoeId",
                principalTable: "PurchaseShoes",
                principalColumn: "PurchaseShoeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Activities_Purchases_PurchaseId",
                table: "Activities",
                column: "PurchaseId",
                principalTable: "Purchases",
                principalColumn: "PurchaseId");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseMessages_Purchases_PurchaseId",
                table: "PurchaseMessages",
                column: "PurchaseId",
                principalTable: "Purchases",
                principalColumn: "PurchaseId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Activities_PurchaseShoes_PurchaseShoeId",
                table: "Activities");

            migrationBuilder.DropForeignKey(
                name: "FK_Activities_Purchases_PurchaseId",
                table: "Activities");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseMessages_Purchases_PurchaseId",
                table: "PurchaseMessages");

            migrationBuilder.DropTable(
                name: "PurchaseShoes");

            migrationBuilder.DropTable(
                name: "Purchases");

            migrationBuilder.DropIndex(
                name: "IX_PurchaseMessages_PurchaseId",
                table: "PurchaseMessages");

            migrationBuilder.DropIndex(
                name: "IX_Activities_PurchaseId",
                table: "Activities");

            migrationBuilder.DropIndex(
                name: "IX_Activities_PurchaseShoeId",
                table: "Activities");

            migrationBuilder.DropColumn(
                name: "PurchaseId",
                table: "PurchaseMessages");

            migrationBuilder.DropColumn(
                name: "PurchaseId",
                table: "Activities");

            migrationBuilder.DropColumn(
                name: "PurchaseShoeId",
                table: "Activities");
        }
    }
}
