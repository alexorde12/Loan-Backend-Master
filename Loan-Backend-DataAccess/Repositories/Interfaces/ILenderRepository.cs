using Loan_Backend_Models.Schema;

namespace Loan_Backend_DataAccess.Repositories.Interfaces
{
    public interface ILenderRepository
    {
        Task<Lender> Add(Lender lender);
        Task<Lender> Update(Lender lender);
        Task<Lender?> GetById(long id);
    }
}
