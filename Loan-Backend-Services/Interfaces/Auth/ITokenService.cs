using Loan_Backend_Models.Schema.Auth;

namespace Loan_Backend_Services.Interfaces.Auth
{
    public interface ITokenService
    {
        Task SaveRefreshToken(string token, string userId);
        Task<RefreshToken?> GetValidRefreshToken(string token);
        Task RevokeRefreshToken(long tokenId);
        Task<RefreshToken?> GetToken(string refreshToken);
        Task<bool> RemoveRefreshToken(long tokenId);
    }
}
