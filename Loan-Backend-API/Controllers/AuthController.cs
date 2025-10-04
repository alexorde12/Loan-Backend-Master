using Loan_Backend_Models.Commons;
using Loan_Backend_Models.Dtos;
using Loan_Backend_Models.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Swashbuckle.AspNetCore.Annotations;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Loan_Backend_API.Controllers
{
    [ApiController]
    [Route(SystemParameters.EndpointsPrefix)]
    public class AuthController(IConfigurationRoot configuration) : ControllerBase
    {
        // NOTA IMPORTANTE: Esta clave DEBE ser IGUAL a la usada en Program.cs
        private string JwtSecretKey = configuration["Authentication:SecretKey"]!;

        // Almacenamiento simulado de Refresh Tokens (En producción: usar DB, ej. Firestore)
        private static readonly List<string> _refreshTokens = new List<string>();

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequestDto model)
        {
            // *** SIMULACIÓN DE VALIDACIÓN DE CREDENCIALES ***
            if (model.Username != "testuser" || model.Password != "password")
            {
                return Unauthorized(new { Message = "Credenciales inválidas." });
            }

            // 1. Credenciales válidas: Generar Access Token
            var accessToken = GenerateJwtToken(model.Username, "Admin");

            // 2. Generar Refresh Token (Larga vida)
            var refreshToken = GenerateRefreshToken();

            // 3. Almacenar el Refresh Token para validación futura
            _refreshTokens.Add(refreshToken);

            return Ok(new
            {
                Token = accessToken,
                RefreshToken = refreshToken, // Enviamos el refresh token al cliente
                Message = "Login exitoso. Usa el Token para acceso y el RefreshToken para renovarlo."
            });
        }

        [HttpPost("refresh")]
        public IActionResult Refresh([FromBody] TokenResponseDto request)
        {
            // 1. Verificar si el Refresh Token existe y es válido
            if (!_refreshTokens.Contains(request.RefreshToken))
            {
                return Unauthorized(new { Message = "Refresh Token inválido o expirado." });
            }

            // 2. Simulación de extracción de claims del token vencido (solo para obtener el usuario/rol)
            // En un caso real, necesitarías lógica para leer el token sin validación de expiración.
            // Para este ejemplo simple, asumimos que el usuario es siempre "testuser" y el rol "Admin"
            var username = "testuser";
            var role = "Admin";

            // 3. Remover el token antiguo (por seguridad, para que no pueda ser usado de nuevo)
            _refreshTokens.Remove(request.RefreshToken);

            // 4. Generar nuevos tokens
            var newAccessToken = GenerateJwtToken(username, role);
            var newRefreshToken = GenerateRefreshToken();

            // 5. Almacenar el nuevo Refresh Token
            _refreshTokens.Add(newRefreshToken);

            return Ok(new
            {
                Token = newAccessToken,
                RefreshToken = newRefreshToken,
                Message = "Token renovado exitosamente."
            });
        }

        private string GenerateJwtToken(string username, string role)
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
                // El Access Token debe tener un tiempo de vida corto (ej. 15-60 minutos)
                Expires = DateTime.UtcNow.AddMinutes(30),
                SigningCredentials = credentials
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);
        }

        private string GenerateRefreshToken()
        {
            // Un Refresh Token es simplemente un string largo e impredecible (ej. GUID)
            return Guid.NewGuid().ToString("N");
        }
    }
}
