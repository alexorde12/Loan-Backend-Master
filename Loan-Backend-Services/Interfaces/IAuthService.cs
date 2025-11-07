using Loan_Backend_Models.Dtos;
using Loan_Backend_Models.Dtos.Entities.Request;

namespace Loan_Backend_Services.Interfaces
{
    public interface IAuthService
    {
        string GenerateJwtToken(string username, string role);
        string GenerateRefreshToken();
        Task<UserRequestDto> VerifyUserInformation(LoginRequestDto loginRequestDto);
        bool VerifyPassword(UserRequestDto userRequest, string incomingPassword);
    }
}
