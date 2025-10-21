using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Loan_Backend_DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class BalanceAddedToLoanAndBalanceAddedToPaymentTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "AmortizedCapital",
                table: "Payments",
                type: "decimal(65,30)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "InterestPaid",
                table: "Payments",
                type: "decimal(65,30)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Balance",
                table: "Loans",
                type: "decimal(65,30)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Fee",
                table: "Loans",
                type: "decimal(65,30)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AmortizedCapital",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "InterestPaid",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "Balance",
                table: "Loans");

            migrationBuilder.DropColumn(
                name: "Fee",
                table: "Loans");
        }
    }
}
