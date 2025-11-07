using Loan_Backend_Models.Dtos.Entities.Request;
using Loan_Backend_Models.Dtos.Entities.Response;
using Loan_Backend_Models.Schema.Auth;

namespace Loan_Backend_Services.Interfaces.Auth
{
    public interface IUserService
    {
        Task<bool> IsUserActiveAsync(string usernameFromToken);
        Task<User?> GetUser(string username);
        Task<UserResponseDto> AddUser(UserRequestDto request);
    }
}
