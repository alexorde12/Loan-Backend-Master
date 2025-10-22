using Loan_Backend_Models.Dtos.Transactions;
using Loan_Backend_Models.Schema;

namespace Loan_Backend_DataAccess.Mappers
{
    public static class LoanDocumentMapperExtension
    {
        public static LoanDocument ToLoanDocumentDbModel(this DocumentDto request, Loan loan)
        {
            if (request == null || loan == null)
                return null!;

            return new LoanDocument
            {
                Name = request.Name,
                LoanId = loan.Id,
                Loan = loan
            };
        }
    }
}
