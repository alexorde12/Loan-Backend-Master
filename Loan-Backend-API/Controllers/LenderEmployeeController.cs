using FluentValidation;
using Loan_Backend_Models.Commons;
using Loan_Backend_Models.Dtos.Entities.Request;
using Loan_Backend_Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Loan_Backend_API.Controllers
{
    [ApiController]
    [Route(SystemParameters.EndpointsPrefix)]
    [Authorize]
    public class LenderEmployeeController(ILenderEmployeeService lenderEmployeeService,
        IValidator<EmployeeRequestDto> employeeRequestValidator) : ControllerBase
    {
        [HttpPost("addPartialEmployee")]
        public async Task<IActionResult> Add([FromBody] EmployeeRequestDto model)
        {
            await employeeRequestValidator.ValidateAndThrowAsync(model).ConfigureAwait(false);

            try
            {
                var response = await lenderEmployeeService.AddPartialEmployee(model).ConfigureAwait(false);
                if (response == null)
                    return BadRequest(new { Message = "Unable to create employee." });
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Internal server error.", Details = ex.Message });
            }
        }
    }
}
