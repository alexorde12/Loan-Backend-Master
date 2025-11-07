using Loan_Backend_DataAccess.Repositories.Interfaces;
using Loan_Backend_Models.Schema;
using Loan_Backend_Models.Schema.Auth;
using Microsoft.EntityFrameworkCore;

namespace Loan_Backend_DataAccess.Repositories
{
    public class LoanDocumentRepository(LoanAppContext context) : ILoanDocumentRepository
    {
        public async Task<LoanDocument> Add(LoanDocument loanDocument)
        {
            context.LoanDocuments.Add(loanDocument);
            await context.SaveChangesAsync();
            return loanDocument;
        }

        public async Task<LoanDocument> Update(LoanDocument loanDocument)
        {
            _ = await context.LoanDocuments
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == loanDocument.Id) ?? throw new KeyNotFoundException($"Document Loan with ID {loanDocument.Id} not found.");

            context.LoanDocuments.Attach(loanDocument);
            context.Entry(loanDocument).State = EntityState.Modified;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException(
                    "An error ocurred saving changes in database.", ex);
            }

            return loanDocument;
        }
    }
}
