using Loan_Backend_DataAccess.Repositories.Interfaces.Auth;
using Loan_Backend_Models.Commons;
using Loan_Backend_Models.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace Loan_Backend_API.Controllers
{
    [ApiController]
    [Route(SystemParameters.EndpointsPrefix)]
    public class UserController(IUserRepository userRepository) : ControllerBase
    {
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

        [HttpGet("users")]
        [Authorize]
        public async Task<IActionResult> GetPublicData()
        {
            var userCreated = await userRepository.Get("Churumaju");
            
            if (userCreated == null)
                return BadRequest(new { Message = "User not found." });

            return Ok(new UserResponseDto
            {
                Username = userCreated?.Username,
                Email = userCreated?.LenderEmployee?.Email,
                Role = userCreated?.Rol?.Name
            });
        }

        internal class UserResponseDto
        {
            public string? Username { get; set; }
            public string? Email { get; set; }
            public string? Role { get; set; }
        }
    }
}
