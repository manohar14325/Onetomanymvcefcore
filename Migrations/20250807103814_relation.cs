using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MvcController.Migrations
{
    /// <inheritdoc />
    public partial class relation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "catId",
                table: "Employee",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Employee_catId",
                table: "Employee",
                column: "catId");

            migrationBuilder.AddForeignKey(
                name: "FK_Employee_Categories_catId",
                table: "Employee",
                column: "catId",
                principalTable: "Categories",
                principalColumn: "CategoryId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Employee_Categories_catId",
                table: "Employee");

            migrationBuilder.DropIndex(
                name: "IX_Employee_catId",
                table: "Employee");

            migrationBuilder.DropColumn(
                name: "catId",
                table: "Employee");
        }
    }
}
