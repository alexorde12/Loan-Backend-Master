using Loan_Backend_Models.Schema;

namespace Loan_Backend_DataAccess.Repositories.Interfaces
{
    public interface ILenderEmployeeRepository
    {
        Task<LenderEmployee> Add(LenderEmployee lenderEmployee);
        Task<IEnumerable<LenderEmployee>> GetAll();
        Task<LenderEmployee?> GetById(long id);
        Task<LenderEmployee> Update(LenderEmployee lenderEmployee);
    }
}
