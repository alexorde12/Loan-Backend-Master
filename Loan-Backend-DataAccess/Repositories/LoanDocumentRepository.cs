using Loan_Backend_DataAccess.Repositories.Interfaces;
using Loan_Backend_Models.Schema;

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
            context.LoanDocuments.Update(loanDocument);
            await context.SaveChangesAsync();
            return loanDocument;
        }
    }
}
