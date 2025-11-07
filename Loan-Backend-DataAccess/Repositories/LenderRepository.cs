using Loan_Backend_DataAccess.Repositories.Interfaces;
using Loan_Backend_Models.Schema;

namespace Loan_Backend_DataAccess.Repositories
{
    public class LenderRepository(LoanAppContext context) : ILenderRepository
    {
        public async Task<Lender> Add(Lender lender)
        {
            context.Lenders.Add(lender);
            try
            {
                await context.SaveChangesAsync();
            }
            catch (Exception ex)
            {

                throw;
            }
            return lender;
        }

        public async Task<Lender> Update(Lender lender)
        {
            context.Lenders.Update(lender);
            await context.SaveChangesAsync();
            return lender;
        }

        public async Task<Lender?> GetById(long id)
        {
            return await context.Lenders.FindAsync(id);
        }
    }
}
