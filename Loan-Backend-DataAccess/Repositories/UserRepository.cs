using Loan_Backend_DataAccess.Repositories.Interfaces;
using Loan_Backend_Models.Schema.Auth;
using Microsoft.EntityFrameworkCore;

namespace Loan_Backend_DataAccess.Repositories
{
    public class UserRepository(LoanAppContext context) : IUserRepository
    {
        public async Task<User?> GetUserStatus(string username)
        {
            return await context.Users
                .Include(x => x.Rol)
                .FirstOrDefaultAsync(x => x.Username == username);
        }
    }
}
