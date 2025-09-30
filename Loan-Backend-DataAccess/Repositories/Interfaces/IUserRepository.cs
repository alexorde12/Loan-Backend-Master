using Loan_Backend_Models.Schema.Auth;

namespace Loan_Backend_DataAccess.Repositories.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetUserStatus(string username);
    }
}
