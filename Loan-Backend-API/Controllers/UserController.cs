using Loan_Backend_Models.Commons;
using Loan_Backend_Models.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace Loan_Backend_API.Controllers
{
    [ApiController]
    [Route(SystemParameters.EndpointsPrefix)]
    public class UserController : ControllerBase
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

            // to-do
            // validate user status and validate valid token - middleware
            // after valiudations return name, lastname, email
        }
    }
}
