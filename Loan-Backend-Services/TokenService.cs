using Azure.Core;
using Loan_Backend_DataAccess;
using Loan_Backend_Models.Schema.Auth;
using Loan_Backend_Services.Interfaces.Auth;
using Microsoft.EntityFrameworkCore;

namespace Loan_Backend_Services
{
    public class TokenService(LoanAppContext context) : ITokenService
    {
        public async Task SaveRefreshToken(string token, string userId)
        {
            var newRefreshToken = new RefreshToken
            {
                Token = token,
                UserId = userId,
                ExpiresAt = DateTime.UtcNow.AddDays(7),
                CreatedAt = DateTime.UtcNow,
                IsRevoked = false
            };

            context.RefreshTokens.Add(newRefreshToken);
            await context.SaveChangesAsync();
        }

        public async Task<RefreshToken?> GetValidRefreshToken(string token)
        {
            return await context.RefreshTokens
                .FirstOrDefaultAsync(rt => rt.Token == token &&
                                           !rt.IsRevoked &&
                                           rt.ExpiresAt > DateTime.UtcNow);
        }

        public async Task RevokeRefreshToken(long tokenId)
        {
            var token = await context.RefreshTokens.FindAsync(tokenId);
            if (token != null)
            {
                token.IsRevoked = true;
                await context.SaveChangesAsync();
            }
        }

        public async Task<bool> RemoveRefreshToken(long tokenId)
        {
            bool response = false;
            var token = await context.RefreshTokens.FindAsync(tokenId);
            if (token != null)
            {
                context.Remove(token);
                await context.SaveChangesAsync();
                response = true;
            }
            return response;
        }

        public async Task<RefreshToken?> GetToken(string refreshToken)
        {
            return await context.RefreshTokens
                .FirstOrDefaultAsync(rt => rt.Token == refreshToken);
        }
    }
}
