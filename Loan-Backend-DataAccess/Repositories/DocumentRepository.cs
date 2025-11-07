using Loan_Backend_DataAccess.Repositories.Interfaces;
using Loan_Backend_Models.Schema;
using Loan_Backend_Models.Schema.Auth;
using Microsoft.EntityFrameworkCore;

namespace Loan_Backend_DataAccess.Repositories
{
    public class DocumentRepository(LoanAppContext context) : IDocumentRepository
    {
        public async Task<Document> Add(Document document)
        {
            context.Documents.Add(document);
            await context.SaveChangesAsync();
            return document;
        }

        public async Task<bool> Delete(long documentId)
        {
            var document = await context.Documents.FindAsync(documentId);
            if (document == null)
            {
                return false;
            }
            context.Documents.Remove(document);
            return true;
        }

        public async Task<Document?> GetById(long documentId)
        {
            return await context.Documents.FindAsync(documentId);
        }

        public async Task<Document> Update(Document document)
        {
            _ = await context.Documents
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == document.Id) ?? throw new KeyNotFoundException($"Document with ID {document.Id} not found.");

            context.Documents.Attach(document);
            context.Entry(document).State = EntityState.Modified;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException(
                    "An error ocurred saving changes in database.", ex);
            }

            return document;
        }
    }
}
