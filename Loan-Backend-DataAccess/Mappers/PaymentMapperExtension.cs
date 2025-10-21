using Loan_Backend_DataAccess.Helpers;
using Loan_Backend_Models.Dtos.Transactions;
using Loan_Backend_Models.Schema;

namespace Loan_Backend_DataAccess.Mappers
{
    public static class PaymentMapperExtension
    {
        public static PaymentTransactionDto ToPaymentTransactionModel(this Loan loanInfo, decimal amountPaid)
        {
            if (loanInfo == null || amountPaid <= 0)
                return null!;

            return new PaymentTransactionDto
            {
                PendingAmount = loanInfo.Amount,
                Interest = loanInfo.Interest,
                MonthlyFee = loanInfo.Fee,
                AmountPaid = amountPaid
            };
        }

        public static Payment ToPaymentDbModel(this PaymentTransactionResultDto paymentTransactionResultDto, Loan loan, string? user)
        {
            if (paymentTransactionResultDto == null || loan == null)
                return null!;

            return new Payment
            {
                Loan_Id = loan.Id,
                AmountPaid = paymentTransactionResultDto.AmortizedCapital + paymentTransactionResultDto.InterestPaid,
                AmortizedCapital = paymentTransactionResultDto.AmortizedCapital,
                InterestPaid = paymentTransactionResultDto.InterestPaid,
                Loan = loan,
                CreatedDate = DateTime.Now,
                CreatedUser = AuditHelper.DefineAuditUser(user!),
                ModifiedDate = DateTime.Now,
                ModifiedUser = AuditHelper.DefineAuditUser(user!)
            };
        }
    }
}
