using Loan_Backend_DataAccess.Repositories.Interfaces;
using Loan_Backend_Models.Schema;

namespace Loan_Backend_DataAccess.Repositories
{
    public class LoanCustomerRepository(LoanAppContext context) : ILoanCustomerRepository
    {
        public async Task<LoanCustomer> Add(LoanCustomer loanCustomer)
        {
            context.LoanCustomers.Add(loanCustomer);
            await context.SaveChangesAsync();
            return loanCustomer;
        }
    }
}
