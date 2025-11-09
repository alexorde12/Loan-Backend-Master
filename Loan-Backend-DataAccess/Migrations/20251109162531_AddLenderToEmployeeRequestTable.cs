using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Loan_Backend_DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddLenderToEmployeeRequestTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "LenderId",
                table: "EmployeeRequests",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LenderId",
                table: "EmployeeRequests");
        }
    }
}
