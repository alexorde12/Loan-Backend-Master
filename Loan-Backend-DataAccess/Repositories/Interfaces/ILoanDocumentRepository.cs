using Loan_Backend_Models.Schema;

namespace Loan_Backend_DataAccess.Repositories.Interfaces
{
    public interface ILoanDocumentRepository
    {
        Task<LoanDocument> Add(LoanDocument loanDocument);
        Task<LoanDocument> Update(LoanDocument loanDocument);
    }
}
