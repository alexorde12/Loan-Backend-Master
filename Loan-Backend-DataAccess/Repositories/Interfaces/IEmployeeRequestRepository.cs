using Loan_Backend_Models.Schema;

namespace Loan_Backend_DataAccess.Repositories.Interfaces
{
    public interface IEmployeeRequestRepository
    {
        Task<EmployeeRequest> Add(EmployeeRequest employeeRequest);
        Task<EmployeeRequest> Update(EmployeeRequest employeeRequest);
        Task<EmployeeRequest?> GetById(long id);
        Task<IEnumerable<EmployeeRequest>> GetAllByEmployee(long employeeId);
        Task<IEnumerable<EmployeeRequest>> GetAllByLender(long lenderId);
        Task<bool> Delete(long id);
    }
}
