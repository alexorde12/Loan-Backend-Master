using Loan_Backend_DataAccess.Repositories.Interfaces;
using Loan_Backend_Models.Schema;
using Loan_Backend_Models.Schema.Auth;
using Microsoft.EntityFrameworkCore;

namespace Loan_Backend_DataAccess.Repositories
{
    public class LoanRepository(LoanAppContext context) : ILoanRepository
    {
        public async Task<Loan> Add(Loan loan)
        {
            context.Loans.Add(loan);
            await context.SaveChangesAsync();
            return loan;
        }

        public async Task<Loan> Update(Loan loan)
        {
            _ = await context.Loans
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == loan.Id) ?? throw new KeyNotFoundException($"Loan with ID {loan.Id} not found.");

            context.Loans.Attach(loan);
            context.Entry(loan).State = EntityState.Modified;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException(
                    "An error ocurred saving changes in database.", ex);
            }

            return loan;
        }

        public async Task<IEnumerable<Loan>> GetAll()
        {
            return await context.Loans
                .ToListAsync();
        }

        public async Task<Loan?> GetById(long id)
        {
            return await context.Loans
                .FindAsync(id);
        }
    }
}
