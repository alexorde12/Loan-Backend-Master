using FluentValidation;
using Loan_Backend_Models.Commons;
using Loan_Backend_Models.Dtos.Entities.Request;
using Loan_Backend_Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace Loan_Backend_API.Controllers
{
    [ApiController]
    [Route(SystemParameters.EndpointsPrefix)]
    [Authorize]
    public class LenderController(ILenderService lenderService,
        IValidator<LenderRequestDto> lenderRequestValidator) : ControllerBase
    {
        [HttpPost("add")]
        [SwaggerOperation(Summary = "Create a new Company", Description = "Allow create a new company in the system")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Add([FromBody] LenderRequestDto request)
        {
            await lenderRequestValidator.ValidateAndThrowAsync(request).ConfigureAwait(false);
            try
            {
                var response = await lenderService.AddLender(request).ConfigureAwait(false);
                if (response == null)
                    return BadRequest(new { Message = "Unable to create lender." });
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Internal server error.", Details = ex.Message });
            }
        }
    }
}
