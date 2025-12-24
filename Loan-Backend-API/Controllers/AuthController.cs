using Loan_Backend_Models.Commons;
using Loan_Backend_Models.Dtos;
using Loan_Backend_Services.Interfaces;
using Loan_Backend_Services.Interfaces.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Loan_Backend_API.Controllers
{
    [ApiController]
    [Route(SystemParameters.EndpointsPrefix)]
    public class AuthController(ITokenService tokenService,
        IAuthService authService) : ControllerBase
    {

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto model)
        {
            var userInfo = await authService.VerifyUserInformation(model.Username);

            if (userInfo == null)
                return Unauthorized(new { Message = "Invalid credentials." });

            var validatePassword = authService.VerifyPassword(userInfo, model.Password);

            if (!validatePassword)
                return Unauthorized(new { Message = "Invalid credentials." });

            var userId = userInfo.Email;

            var accessToken = authService.GenerateJwtToken(model.Username, userInfo.Role!);

            var refreshToken = authService.GenerateRefreshToken();

            await tokenService.SaveRefreshToken(refreshToken, userId);

            return Ok(new
            {
                Token = accessToken,
                RefreshToken = refreshToken,
                Message = "Login succesfully. Use the token to access and RefreshToken to renew.",
                userInfo
            });
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] TokenResponseDto request)
        {
            if (string.IsNullOrEmpty(request.RefreshToken))
            {
                return BadRequest(new { Message = "Refresh token is required." });
            }

            // 1. Validate in DB: search the token is not revoked and not expired
            var storedToken = await tokenService.GetValidRefreshToken(request.RefreshToken);

            if (storedToken == null)
            {
                return Unauthorized(new { Message = "Invalid or expired Refresh Token." });
            }

            // 2. Revoke used token (Token Rotation)
            await tokenService.RevokeRefreshToken(storedToken.Id);

            // 3. Get user information to include it in the new access token
            var userInfo = await authService.VerifyUserInformation(storedToken.UserId);

            // 4. Generate new tokens
            var newAccessToken = authService.GenerateJwtToken(userInfo.Email, userInfo.Role!);
            var newRefreshToken = authService.GenerateRefreshToken();

            // 5. Store the new refresh token in DB
            await tokenService.SaveRefreshToken(newRefreshToken, storedToken.UserId);

            // 6. Remove revoked refresh token from the DB
            await tokenService.RemoveRefreshToken(storedToken.Id);

            return Ok(new
            {
                Token = newAccessToken,
                RefreshToken = newRefreshToken,
                Message = "Token renewed successfully."
            });
        }

        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout([FromBody] TokenResponseDto request)
        {
            if (string.IsNullOrEmpty(request.RefreshToken))
            {
                return BadRequest(new { Message = "Refresh token is required for logout." });
            }

            // 1. Buscar el token en la DB
            var storedToken = await tokenService.GetToken(request.RefreshToken);

            if (storedToken == null)
            {
                // Se considera éxito, ya que el objetivo (que el token no sea válido) se cumple.
                return Ok(new { Message = "Logout successful (token not found or already revoked)." });
            }

            // 2. Revocar el token
            await tokenService.RevokeRefreshToken(storedToken.Id);

            return Ok(new { Message = "Logout successful. Token has been revoked." });
        }
    }
}
