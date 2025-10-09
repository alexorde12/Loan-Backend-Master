using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Loan_Backend_DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class PaymentPlanObjectSetAsNullableInLoanCustomerAndStartEndDateAddedToLoan : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LoanCustomers_PaymentPlans_PaymentPlan_Id",
                table: "LoanCustomers");

            migrationBuilder.DropIndex(
                name: "IX_LoanCustomers_PaymentPlan_Id",
                table: "LoanCustomers");

            migrationBuilder.AddColumn<long>(
                name: "LoanCustomer_Id",
                table: "PaymentPlans",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "EndDate",
                table: "Loans",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "StartDate",
                table: "Loans",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AlterColumn<long>(
                name: "PaymentPlan_Id",
                table: "LoanCustomers",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentPlans_LoanCustomer_Id",
                table: "PaymentPlans",
                column: "LoanCustomer_Id");

            migrationBuilder.CreateIndex(
                name: "IX_LoanCustomers_PaymentPlan_Id",
                table: "LoanCustomers",
                column: "PaymentPlan_Id");

            migrationBuilder.AddForeignKey(
                name: "FK_LoanCustomers_PaymentPlans_PaymentPlan_Id",
                table: "LoanCustomers",
                column: "PaymentPlan_Id",
                principalTable: "PaymentPlans",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PaymentPlans_LoanCustomers_LoanCustomer_Id",
                table: "PaymentPlans",
                column: "LoanCustomer_Id",
                principalTable: "LoanCustomers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LoanCustomers_PaymentPlans_PaymentPlan_Id",
                table: "LoanCustomers");

            migrationBuilder.DropForeignKey(
                name: "FK_PaymentPlans_LoanCustomers_LoanCustomer_Id",
                table: "PaymentPlans");

            migrationBuilder.DropIndex(
                name: "IX_PaymentPlans_LoanCustomer_Id",
                table: "PaymentPlans");

            migrationBuilder.DropIndex(
                name: "IX_LoanCustomers_PaymentPlan_Id",
                table: "LoanCustomers");

            migrationBuilder.DropColumn(
                name: "LoanCustomer_Id",
                table: "PaymentPlans");

            migrationBuilder.DropColumn(
                name: "EndDate",
                table: "Loans");

            migrationBuilder.DropColumn(
                name: "StartDate",
                table: "Loans");

            migrationBuilder.AlterColumn<long>(
                name: "PaymentPlan_Id",
                table: "LoanCustomers",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_LoanCustomers_PaymentPlan_Id",
                table: "LoanCustomers",
                column: "PaymentPlan_Id",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_LoanCustomers_PaymentPlans_PaymentPlan_Id",
                table: "LoanCustomers",
                column: "PaymentPlan_Id",
                principalTable: "PaymentPlans",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
