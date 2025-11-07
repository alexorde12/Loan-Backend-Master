using Loan_Backend_DataAccess.Repositories.Interfaces;
using Loan_Backend_Models.Schema;
using Loan_Backend_Models.Schema.Auth;
using Microsoft.EntityFrameworkCore;

namespace Loan_Backend_DataAccess.Repositories
{
    public class LenderRepository(LoanAppContext context) : ILenderRepository
    {
        public async Task<Lender> Add(Lender lender)
        {
            context.Lenders.Add(lender);
            await context.SaveChangesAsync();
            return lender;
        }

        public async Task<Lender> Update(Lender lender)
        {
            _ = await context.Lenders
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == lender.Id) ?? throw new KeyNotFoundException($"Lender with ID {lender.Id} not found.");

            context.Lenders.Attach(lender);
            context.Entry(lender).State = EntityState.Modified;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException(
                    "An error ocurred saving changes in database.", ex);
            }

            return lender;
        }

        public async Task<Lender?> GetById(long id)
        {
            return await context.Lenders.FindAsync(id);
        }
    }
}
