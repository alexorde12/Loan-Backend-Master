using Loan_Backend_DataAccess.Repositories.Interfaces;
using Loan_Backend_Models.Schema;
using Microsoft.EntityFrameworkCore;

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

        public async Task<LoanCustomer?> GetByLoanId(long loanId)
        {
            return await context.LoanCustomers
                .Include(x => x.Loan)
                .Include(x => x.Customer)
                .FirstOrDefaultAsync(x => x.Loan_Id == loanId);
        }
    }
}
