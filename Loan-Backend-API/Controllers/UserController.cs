using FluentValidation;
using Loan_Backend_DataAccess.Repositories.Interfaces.Auth;
using Loan_Backend_Models.Commons;
using Loan_Backend_Models.Dtos.Entities.Request;
using Loan_Backend_Models.Enums;
using Loan_Backend_Services.Interfaces.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace Loan_Backend_API.Controllers
{
    [ApiController]
    [Route(SystemParameters.EndpointsPrefix)]
    public class UserController(IValidator<UserRequestDto> userRequestValidator,
        IUserService userService) : ControllerBase
    {
        [AllowAnonymous]
        [HttpPost]
        [SwaggerOperation(Summary = "Create a new User", Description = "Allow create a new user in the system")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Add([FromBody] UserRequestDto request)
        {
            await userRequestValidator.ValidateAndThrowAsync(request).ConfigureAwait(false);

            try
            {
                var response = await userService.AddUser(request).ConfigureAwait(false);

                return Ok(response);
            }
            catch (Exception ex)
            {
                string messsage = null!;
                if (ex.Message.Contains("Duplicate entry"))
                    messsage = "Email already registered.";

                return StatusCode(500, new { Message = messsage ?? "Internal server error.", Details = ex.Message });
            }
        }

        [Authorize]
        [HttpGet("UserStatus")]
        [SwaggerOperation(Summary = "Get a User status", Description = "Allow get the user status")]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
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
    }
}
