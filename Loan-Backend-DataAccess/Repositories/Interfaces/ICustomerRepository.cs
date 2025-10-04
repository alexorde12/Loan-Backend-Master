using Loan_Backend_Models.Schema;

namespace Loan_Backend_DataAccess.Repositories.Interfaces
{
    public interface ICustomerRepository
    {
        Task<Customer> Add(Customer customer);
        Task<Customer> Update(Customer customer);
        Task<Customer?> GetById(long id);
        Task<IEnumerable<Customer>> GetAll();
    }
}
