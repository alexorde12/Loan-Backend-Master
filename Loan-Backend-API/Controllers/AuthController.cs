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
    public class AuthController : ControllerBase
    {
        [HttpPost("login")]
        [SwaggerOperation(Summary = "Get a JWT", Description = "Auth a user into the system.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult Login([FromBody] LoginRequestDto request)
        {
            if (request.Username != "admin" || request.Password != "1234")
                return Unauthorized();

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("EstaEsUnaClaveSuperSeguraDe32Bytes!"));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, request.Username),
                new Claim(ClaimTypes.Role, "Administrador")
            };

            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: creds);

            return Ok(new
            {
                token = new JwtSecurityTokenHandler().WriteToken(token)
            });
        }

        [Authorize]
        [HttpGet("UserStatus")]
        [SwaggerOperation(Summary = "Get a User status", Description = "Allow get the user status")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult GetUserStatus(long userId)
        {
            if (userId == 0)
                return Unauthorized();

            return Ok(new
            {
                status = UserStatuses.Active
            });
        }

        [HttpPost("refresh")]
        public IActionResult Refresh([FromBody] string refreshToken)
        {
            // Aquí deberías validar el refresh token contra tu base de datos
            var isValid = true; // Simulación

            if (!isValid)
                return Unauthorized();

            var tokens = GenerateTokens("admin"); // Idealmente, obtienes el usuario desde el refresh token
            return Ok(tokens);
        }

        private TokenResponseDto GenerateTokens(string username)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("ClaveSeguraDe32CaracteresExactos!!"));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, username),
                new Claim(ClaimTypes.Role, "Usuario")
            };

            var accessToken = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(15),
                signingCredentials: creds);

            var refreshToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));

            // Aquí podrías guardar el refresh token en la base de datos con su expiración

            return new TokenResponseDto
            {
                AccessToken = new JwtSecurityTokenHandler().WriteToken(accessToken),
                RefreshToken = refreshToken
            };
        }
    }
}
