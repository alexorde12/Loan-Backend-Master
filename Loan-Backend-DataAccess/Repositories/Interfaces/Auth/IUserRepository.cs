using Loan_Backend_Models.Schema.Auth;

namespace Loan_Backend_DataAccess.Repositories.Interfaces.Auth
{
    public interface IUserRepository
    {
        Task<User> Add(User user);
        Task<User> Update(User user);
        Task<User?> Get(string username);
        Task<IEnumerable<User>> GetAll();
        Task<User?> GetUserStatus(string username);
    }
}
