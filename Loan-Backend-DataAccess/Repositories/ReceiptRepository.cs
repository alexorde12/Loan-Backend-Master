using Loan_Backend_DataAccess.Repositories.Interfaces;
using Loan_Backend_Models.Schema;
using Loan_Backend_Models.Schema.Auth;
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
            _ = await context.Receipts
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == receipt.Id) ?? throw new KeyNotFoundException($"Receipt with ID {receipt.Id} not found.");

            context.Receipts.Attach(receipt);
            context.Entry(receipt).State = EntityState.Modified;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException(
                    "An error ocurred saving changes in database.", ex);
            }

            return receipt;
        }
    }
}
