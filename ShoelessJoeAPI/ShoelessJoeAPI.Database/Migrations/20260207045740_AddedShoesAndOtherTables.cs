using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ShoelessJoeAPI.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddedShoesAndOtherTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "FootOptionId",
                table: "Activities",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ManufacturerId",
                table: "Activities",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ModelId",
                table: "Activities",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShoeCollectionId",
                table: "Activities",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ShoeId",
                table: "Activities",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "FootOptions",
                columns: table => new
                {
                    FootOptionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FootOptions", x => x.FootOptionId);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Manufacturers",
                columns: table => new
                {
                    ManufacturerId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ManufacturerName = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Manufacturers", x => x.ManufacturerId);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Models",
                columns: table => new
                {
                    ModelId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ManufacturerId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Models", x => x.ModelId);
                    table.ForeignKey(
                        name: "FK_Models_Manufacturers_ManufacturerId",
                        column: x => x.ManufacturerId,
                        principalTable: "Manufacturers",
                        principalColumn: "ManufacturerId",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ShoeCollections",
                columns: table => new
                {
                    ShoeCollectionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    ModelId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShoeCollections", x => x.ShoeCollectionId);
                    table.ForeignKey(
                        name: "FK_ShoeCollections_Models_ModelId",
                        column: x => x.ModelId,
                        principalTable: "Models",
                        principalColumn: "ModelId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ShoeCollections_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Shoes",
                columns: table => new
                {
                    ShoeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Size = table.Column<decimal>(type: "decimal(65,30)", nullable: false),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    FootOptionId = table.Column<int>(type: "int", nullable: false),
                    ShoeCollectionId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Shoes", x => x.ShoeId);
                    table.ForeignKey(
                        name: "FK_Shoes_FootOptions_FootOptionId",
                        column: x => x.FootOptionId,
                        principalTable: "FootOptions",
                        principalColumn: "FootOptionId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Shoes_ShoeCollections_ShoeCollectionId",
                        column: x => x.ShoeCollectionId,
                        principalTable: "ShoeCollections",
                        principalColumn: "ShoeCollectionId",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_Activities_FootOptionId",
                table: "Activities",
                column: "FootOptionId");

            migrationBuilder.CreateIndex(
                name: "IX_Activities_ManufacturerId",
                table: "Activities",
                column: "ManufacturerId");

            migrationBuilder.CreateIndex(
                name: "IX_Activities_ModelId",
                table: "Activities",
                column: "ModelId");

            migrationBuilder.CreateIndex(
                name: "IX_Activities_ShoeCollectionId",
                table: "Activities",
                column: "ShoeCollectionId");

            migrationBuilder.CreateIndex(
                name: "IX_Activities_ShoeId",
                table: "Activities",
                column: "ShoeId");

            migrationBuilder.CreateIndex(
                name: "IX_Models_ManufacturerId",
                table: "Models",
                column: "ManufacturerId");

            migrationBuilder.CreateIndex(
                name: "IX_ShoeCollections_ModelId",
                table: "ShoeCollections",
                column: "ModelId");

            migrationBuilder.CreateIndex(
                name: "IX_ShoeCollections_UserId",
                table: "ShoeCollections",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Shoes_FootOptionId",
                table: "Shoes",
                column: "FootOptionId");

            migrationBuilder.CreateIndex(
                name: "IX_Shoes_ShoeCollectionId",
                table: "Shoes",
                column: "ShoeCollectionId");

            migrationBuilder.AddForeignKey(
                name: "FK_Activities_FootOptions_FootOptionId",
                table: "Activities",
                column: "FootOptionId",
                principalTable: "FootOptions",
                principalColumn: "FootOptionId");

            migrationBuilder.AddForeignKey(
                name: "FK_Activities_Manufacturers_ManufacturerId",
                table: "Activities",
                column: "ManufacturerId",
                principalTable: "Manufacturers",
                principalColumn: "ManufacturerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Activities_Models_ModelId",
                table: "Activities",
                column: "ModelId",
                principalTable: "Models",
                principalColumn: "ModelId");

            migrationBuilder.AddForeignKey(
                name: "FK_Activities_ShoeCollections_ShoeCollectionId",
                table: "Activities",
                column: "ShoeCollectionId",
                principalTable: "ShoeCollections",
                principalColumn: "ShoeCollectionId");

            migrationBuilder.AddForeignKey(
                name: "FK_Activities_Shoes_ShoeId",
                table: "Activities",
                column: "ShoeId",
                principalTable: "Shoes",
                principalColumn: "ShoeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Activities_FootOptions_FootOptionId",
                table: "Activities");

            migrationBuilder.DropForeignKey(
                name: "FK_Activities_Manufacturers_ManufacturerId",
                table: "Activities");

            migrationBuilder.DropForeignKey(
                name: "FK_Activities_Models_ModelId",
                table: "Activities");

            migrationBuilder.DropForeignKey(
                name: "FK_Activities_ShoeCollections_ShoeCollectionId",
                table: "Activities");

            migrationBuilder.DropForeignKey(
                name: "FK_Activities_Shoes_ShoeId",
                table: "Activities");

            migrationBuilder.DropTable(
                name: "Shoes");

            migrationBuilder.DropTable(
                name: "FootOptions");

            migrationBuilder.DropTable(
                name: "ShoeCollections");

            migrationBuilder.DropTable(
                name: "Models");

            migrationBuilder.DropTable(
                name: "Manufacturers");

            migrationBuilder.DropIndex(
                name: "IX_Activities_FootOptionId",
                table: "Activities");

            migrationBuilder.DropIndex(
                name: "IX_Activities_ManufacturerId",
                table: "Activities");

            migrationBuilder.DropIndex(
                name: "IX_Activities_ModelId",
                table: "Activities");

            migrationBuilder.DropIndex(
                name: "IX_Activities_ShoeCollectionId",
                table: "Activities");

            migrationBuilder.DropIndex(
                name: "IX_Activities_ShoeId",
                table: "Activities");

            migrationBuilder.DropColumn(
                name: "FootOptionId",
                table: "Activities");

            migrationBuilder.DropColumn(
                name: "ManufacturerId",
                table: "Activities");

            migrationBuilder.DropColumn(
                name: "ModelId",
                table: "Activities");

            migrationBuilder.DropColumn(
                name: "ShoeCollectionId",
                table: "Activities");

            migrationBuilder.DropColumn(
                name: "ShoeId",
                table: "Activities");
        }
    }
}
