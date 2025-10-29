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
        IAuthService authService,
        IUserService userService) : ControllerBase
    {

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto model)
        {
            // *** SIMULACIÓN DE VALIDACIÓN DE CREDENCIALES ***
            if (string.IsNullOrEmpty(model.Username) || string.IsNullOrEmpty(model.Password))
            {
                return Unauthorized(new { Message = "Invalid credentials." });
            }

            // Todo: Aquí deberías validar las credenciales contra tu base de datos e implementar hash para passwords.

            // NOTA: En un sistema real, aquí obtendrías el ID del usuario de tu DB.
            var userId = "churumaju_id_123";

            // 1. Credenciales válidas: Generar Access Token
            var accessToken = authService.GenerateJwtToken(model.Username, "Superadmin");

            // 2. Generar Refresh Token (Larga vida)
            var refreshToken = authService.GenerateRefreshToken();

            // 3. Almacenar el Refresh Token para validación futura
            await tokenService.SaveRefreshToken(refreshToken, userId);

            return Ok(new
            {
                Token = accessToken,
                RefreshToken = refreshToken, // Enviamos el refresh token al cliente
                Message = "Login succesfully. Use the token to access and RefreshToken to renew."
            });
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] TokenResponseDto request)
        {
            if (string.IsNullOrEmpty(request.RefreshToken))
            {
                return BadRequest(new { Message = "Refresh token is required." });
            }

            // 1. Validar en la DB: busca que no esté revocado y no haya expirado.
            var storedToken = await tokenService.GetValidRefreshToken(request.RefreshToken);

            if (storedToken == null)
            {
                return Unauthorized(new { Message = "Invalid or expired Refresh Token." });
            }

            // 2. Revocar el token usado (Token Rotation)
            await tokenService.RevokeRefreshToken(storedToken.Id);

            // 3. Simulación de datos del usuario (usando el UserId del token almacenado)
            var username = "Churumaju";
            var role = "Superadmin";

            // 4. Generar nuevos tokens
            var newAccessToken = authService.GenerateJwtToken(username, role);
            var newRefreshToken = authService.GenerateRefreshToken();

            // 5. Almacenar el nuevo Refresh Token en la DB
            await tokenService.SaveRefreshToken(newRefreshToken, storedToken.UserId);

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
