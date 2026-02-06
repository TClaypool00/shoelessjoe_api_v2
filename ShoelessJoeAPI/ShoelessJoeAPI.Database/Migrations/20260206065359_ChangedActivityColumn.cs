using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ShoelessJoeAPI.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class ChangedActivityColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DescriptionItems_Activities_ActivityId",
                table: "DescriptionItems");

            migrationBuilder.DropColumn(
                name: "UserUpdateId",
                table: "DescriptionItems");

            migrationBuilder.AlterColumn<int>(
                name: "ActivityId",
                table: "DescriptionItems",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_DescriptionItems_Activities_ActivityId",
                table: "DescriptionItems",
                column: "ActivityId",
                principalTable: "Activities",
                principalColumn: "ActivityId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DescriptionItems_Activities_ActivityId",
                table: "DescriptionItems");

            migrationBuilder.AlterColumn<int>(
                name: "ActivityId",
                table: "DescriptionItems",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "UserUpdateId",
                table: "DescriptionItems",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddForeignKey(
                name: "FK_DescriptionItems_Activities_ActivityId",
                table: "DescriptionItems",
                column: "ActivityId",
                principalTable: "Activities",
                principalColumn: "ActivityId");
        }
    }
}
