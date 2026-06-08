using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ShoelessJoeAPI.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class RemovedPurchaseAndPurchaseShoes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropForeignKey(
            //    name: "FK_Activities_PurchaseShoe_PurchaseShoeId",
            //    table: "Activities");

            //migrationBuilder.DropForeignKey(
            //    name: "FK_Activities_Purchase_PurchaseId",
            //    table: "Activities");

            //migrationBuilder.DropForeignKey(
            //    name: "FK_PurchaseMessages_Purchase_PurchaseId",
            //    table: "PurchaseMessages");

            //migrationBuilder.DropTable(
            //    name: "PurchaseShoe");

            migrationBuilder.DropTable(
                name: "Purchase");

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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
                name: "Purchase",
                columns: table => new
                {
                    PurchaseId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    BuyerId = table.Column<int>(type: "int", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    DatePurchased = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Purchase", x => x.PurchaseId);
                    table.ForeignKey(
                        name: "FK_Purchase_Users_BuyerId",
                        column: x => x.BuyerId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "PurchaseShoe",
                columns: table => new
                {
                    PurchaseShoeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    PurchaseId = table.Column<int>(type: "int", nullable: false),
                    ShoeId = table.Column<int>(type: "int", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PurchaseShoe", x => x.PurchaseShoeId);
                    table.ForeignKey(
                        name: "FK_PurchaseShoe_Purchase_PurchaseId",
                        column: x => x.PurchaseId,
                        principalTable: "Purchase",
                        principalColumn: "PurchaseId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PurchaseShoe_Shoes_ShoeId",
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
                name: "IX_Purchase_BuyerId",
                table: "Purchase",
                column: "BuyerId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseShoe_PurchaseId",
                table: "PurchaseShoe",
                column: "PurchaseId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseShoe_ShoeId",
                table: "PurchaseShoe",
                column: "ShoeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Activities_PurchaseShoe_PurchaseShoeId",
                table: "Activities",
                column: "PurchaseShoeId",
                principalTable: "PurchaseShoe",
                principalColumn: "PurchaseShoeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Activities_Purchase_PurchaseId",
                table: "Activities",
                column: "PurchaseId",
                principalTable: "Purchase",
                principalColumn: "PurchaseId");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseMessages_Purchase_PurchaseId",
                table: "PurchaseMessages",
                column: "PurchaseId",
                principalTable: "Purchase",
                principalColumn: "PurchaseId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
