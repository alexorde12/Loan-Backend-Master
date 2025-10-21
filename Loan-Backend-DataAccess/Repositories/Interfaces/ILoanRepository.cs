using Loan_Backend_Models.Schema;

namespace Loan_Backend_DataAccess.Repositories.Interfaces
{
    public interface ILoanRepository
    {
        Task<Loan> Add(Loan loan);
        Task<Loan> Update(Loan loan);
        Task<IEnumerable<Loan>> GetAll();
        Task<Loan?> GetById(long id);
    }
}
