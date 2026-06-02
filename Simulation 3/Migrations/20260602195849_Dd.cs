using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Simulation_3.Migrations
{
    /// <inheritdoc />
    public partial class Dd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Members_Positions_PositionId1",
                table: "Members");

            migrationBuilder.DropIndex(
                name: "IX_Members_PositionId1",
                table: "Members");

            migrationBuilder.DropColumn(
                name: "PositionId1",
                table: "Members");

            migrationBuilder.AlterColumn<int>(
                name: "PositionId",
                table: "Members",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_Members_PositionId",
                table: "Members",
                column: "PositionId");

            migrationBuilder.AddForeignKey(
                name: "FK_Members_Positions_PositionId",
                table: "Members",
                column: "PositionId",
                principalTable: "Positions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Members_Positions_PositionId",
                table: "Members");

            migrationBuilder.DropIndex(
                name: "IX_Members_PositionId",
                table: "Members");

            migrationBuilder.AlterColumn<string>(
                name: "PositionId",
                table: "Members",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "PositionId1",
                table: "Members",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Members_PositionId1",
                table: "Members",
                column: "PositionId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Members_Positions_PositionId1",
                table: "Members",
                column: "PositionId1",
                principalTable: "Positions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
