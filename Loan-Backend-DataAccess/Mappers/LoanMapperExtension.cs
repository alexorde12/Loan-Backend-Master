using Loan_Backend_DataAccess.Helpers;
using Loan_Backend_Models.Commons;
using Loan_Backend_Models.Dtos.Entities.Request;
using Loan_Backend_Models.Dtos.Transactions;
using Loan_Backend_Models.Schema;

namespace Loan_Backend_DataAccess.Mappers
{
    public static class LoanMapperExtension
    {
        public static LoanCustomer ToLoanCustomerDbModel(this LoanRequestDto loanRequestDto,
            Customer customer,
            LenderEmployee employee,
            Loan loan)
        {
            if (loanRequestDto is null)
                return null!;

            return new LoanCustomer
            {
                Customer_Id = loanRequestDto.CustomerId,
                Loan_Id = loan.Id,
                LenderEmployee_Id = loanRequestDto.EmployeeId,
                Customer = customer,
                Loan = loan,
                LenderEmployee = employee,
                CreatedDate = DateTime.Now,
                CreatedUser = AuditHelper.DefineAuditUser(loanRequestDto.User!),
                ModifiedDate = DateTime.Now,
                ModifiedUser = AuditHelper.DefineAuditUser(loanRequestDto.User!)
            };
        }

        public static Loan ToLoanDbModel(this LoanRequestDto loanRequestDto)
        {
            if (loanRequestDto is null)
                return null!;

            return new Loan
            {
                Amount = loanRequestDto.Amount,
                Interest = loanRequestDto.Interest,
                TermInMonths = loanRequestDto.TermInMonths,
                StartDate = loanRequestDto.StartDate,
                EndDate = loanRequestDto.StartDate.AddMonths(loanRequestDto.TermInMonths),
                Fee = LoanAuxiliarMethods.CalculateMonthlyFee(loanRequestDto.Amount, loanRequestDto.Interest, loanRequestDto.TermInMonths),
                Balance = loanRequestDto.Amount,
                CreatedDate = DateTime.Now,
                CreatedUser = AuditHelper.DefineAuditUser(loanRequestDto.User!),
                ModifiedDate = DateTime.Now,
                ModifiedUser = AuditHelper.DefineAuditUser(loanRequestDto.User!)
            };
        }
    }
}
