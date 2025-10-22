using Loan_Backend_Models.Schema.Auth;

namespace Loan_Backend_DataAccess.Repositories.Interfaces.Auth
{
    public interface IRolRepository
    {
        Task<Role> Add(Role rol);
        Task<Role> Update(Role rol);
        Task<Role?> GetById(long id);
        Task<IEnumerable<Role>> GetAll();
    }
}
