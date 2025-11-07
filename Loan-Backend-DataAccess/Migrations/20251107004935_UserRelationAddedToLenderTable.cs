using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Loan_Backend_DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class UserRelationAddedToLenderTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "UserId",
                table: "Lenders",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Lenders_UserId",
                table: "Lenders",
                column: "UserId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Lenders_Users_UserId",
                table: "Lenders",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Lenders_Users_UserId",
                table: "Lenders");

            migrationBuilder.DropIndex(
                name: "IX_Lenders_UserId",
                table: "Lenders");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Lenders");
        }
    }
}
