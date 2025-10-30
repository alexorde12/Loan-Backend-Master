using Loan_Backend_DataAccess.Mappers;
using Loan_Backend_Models.Dtos;
using Loan_Backend_Models.Dtos.Entities.Request;
using Loan_Backend_Services.Interfaces;
using Loan_Backend_Services.Interfaces.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Loan_Backend_Services
{
    public class AuthService(IUserService userService,
        IConfiguration configuration,
        IPasswordHasher<EmployeeRequestDto> passwordHasher) : IAuthService
    {
        private readonly string JwtSecretKey = configuration["Authentication:SecretKey"]!;
        public string GenerateJwtToken(string username, string role)
        {
            var key = Encoding.UTF8.GetBytes(JwtSecretKey);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, username),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.Name, username),
                new Claim(ClaimTypes.Role, role)
            };

            var securityKey = new SymmetricSecurityKey(key);
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(30),
                SigningCredentials = credentials
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);
        }

        public string GenerateRefreshToken()
        {
            const int tokenLength = 32;

            var randomNumber = new byte[tokenLength];

            using (var rng = System.Security.Cryptography.RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomNumber);
            }

            return Convert.ToBase64String(randomNumber);
        }

        public bool VerifyPassword(EmployeeRequestDto employee, string incomingPassword)
        {
            var passwordVerificationResult = passwordHasher.VerifyHashedPassword(
                employee,
                employee.Password,
                incomingPassword
            );

            return passwordVerificationResult == PasswordVerificationResult.Success || 
                passwordVerificationResult == PasswordVerificationResult.SuccessRehashNeeded;
        }

        public async Task<EmployeeRequestDto> VerifyUserInformation(LoginRequestDto loginRequestDto)
        {
            var userLoginInfo = await userService.GetUser(loginRequestDto.Username);
            if (userLoginInfo == null)
                return null!;

            return userLoginInfo.ToEmployeeRequestDtoModel();
        }
    }
}
