using Loan_Backend_Models.Schema;

namespace Loan_Backend_DataAccess.Repositories.Interfaces
{
    public interface ILoanCustomerRepository
    {
        Task<LoanCustomer> Add(LoanCustomer loanCustomer);
        Task<LoanCustomer?> GetByLoanId(long loanId);
    }
}
