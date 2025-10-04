using Loan_Backend_DataAccess.Repositories.Interfaces;
using Loan_Backend_Models.Schema;
using Microsoft.EntityFrameworkCore;

namespace Loan_Backend_DataAccess.Repositories
{
    public class ReceiptRepository(LoanAppContext context) : IRecepitRepository
    {
        public async Task<Receipt> Add(Receipt receipt)
        {
            context.Receipts.Add(receipt);
            await context.SaveChangesAsync();
            return receipt;
        }

        public async Task<Receipt?> GetById(long id)
        {
            return await context.Receipts
                .Include(x => x.Payment)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Receipt> Update(Receipt receipt)
        {
            context.Receipts.Update(receipt);
            await context.SaveChangesAsync();
            return receipt;
        }
    }
}
