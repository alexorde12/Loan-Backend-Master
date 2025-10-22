using Loan_Backend_DataAccess.Helpers;
using Loan_Backend_Models.Schema;

namespace Loan_Backend_DataAccess.Mappers
{
    public static class ReceiptMapperExtension
    {
        public static Receipt ToReceiptDbModel(this Payment payment, string customer, long loanId, string user)
        {
            if (payment == null || string.IsNullOrEmpty(customer) || loanId <= 0)
                return null!;

            return new Receipt
            {
                PaymentId = payment.Id,
                LoanId = loanId,
                Customer = customer,
                Payment = payment,
                CreatedDate = DateTime.Now,
                CreatedUser = AuditHelper.DefineAuditUser(user!),
                ModifiedDate = DateTime.Now,
                ModifiedUser = AuditHelper.DefineAuditUser(user!)
            };
        }
    }
}
