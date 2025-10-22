using Loan_Backend_Models.Schema;

namespace Loan_Backend_DataAccess.Repositories.Interfaces
{
    public interface IDocumentRepository
    {
        Task<Document> Add(Document document);
        Task<Document> Update(Document document);
        Task<bool> Delete(long documentId);
        Task<Document?> GetById(long documentId);
    }
}
