using Loan_Backend_Models.Schema;

namespace Loan_Backend_DataAccess.Repositories.Interfaces
{
    public interface IRecepitRepository
    {
        Task<Receipt> Add(Receipt receipt);
        Task<Receipt?> GetById(long id);
        Task<Receipt> Update(Receipt receipt);
    }
}
