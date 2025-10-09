using Loan_Backend_DataAccess.Repositories.Interfaces.Auth;
using Loan_Backend_Services.Interfaces.Auth;

namespace Loan_Backend_Services
{
    public class UserService(IUserRepository userRepository) : IUserService
    {
        public async Task<bool> IsUserActiveAsync(string usernameFromToken)
        {
            var user = await userRepository.GetUserStatus(usernameFromToken);

            return user?.Status == "Active";
        }
    }
}
