using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using System.Security.Claims;

namespace Loan_Backend_API.Controllers
{
    // Aplica el atributo [Authorize] a nivel de controlador para proteger TODOS los métodos
    // a menos que se use [AllowAnonymous]
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Todos los endpoints en este controlador requieren un JWT válido
    public class DataController : ControllerBase
    {
        private static readonly string[] value = ["Dato Secreto 1", "Dato Secreto 2", "Dato Secreto 3"];

        // Endpoint 1: Acceso autorizado y lectura de Claims del token
        [HttpGet("protected")]
        [SwaggerOperation(Summary = "Get dummy data", Description = "Allow get dummy data")]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult GetProtectedData()
        {
            // Cuando la solicitud llega aquí, ya sabemos que el token es válido y no está expirado.

            // Accedemos a la identidad del usuario y sus Claims (datos incluidos en el token)
            var userName = User.Identity?.Name ?? "Usuario Desconocido";
            var role = User.FindFirst(ClaimTypes.Role)?.Value ?? "Sin Rol";
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.FindFirst(ClaimTypes.Name)?.Value; // Intenta obtener el Sub o el Name

            return Ok(new
            {
                Message = $"¡Éxito! Acceso concedido a {userName}.",
                Details = new
                {
                    UserId = userId,
                    Username = userName,
                    Role = role
                },
                Data = value
            });
        }

        // Endpoint 2: Autorización basada en Rol
        // Solo permite el acceso si el token contiene el ClaimTypes.Role igual a "Admin"
        [HttpGet("admin-only")]
        [Authorize(Roles = "Admin")]
        [SwaggerOperation(Summary = "Get dummy data", Description = "Allow get dummy data")]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult GetAdminData()
        {
            // Si el usuario no tiene el rol "Admin" en su token, el API retornará un 403 Forbidden.
            return Ok(new
            {
                Message = "¡Bienvenido, Administrador!",
                SpecialData = new[] { "Datos de configuración", "Reportes de ingresos" }
            });
        }

        // Endpoint 3: Excepción de la regla del controlador (Público)
        [HttpGet("public")]
        [AllowAnonymous] // Permite el acceso a este método incluso si el controlador está protegido con [Authorize]
        [SwaggerOperation(Summary = "Get dummy data", Description = "Allow get dummy data")]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult GetPublicData()
        {
            return Ok(new { Message = "Este endpoint es público (AllowAnonymous)." });
        }
    }
}
