using FluentValidation;
using Loan_Backend_Models.Commons;
using Loan_Backend_Models.Dtos.Entities.Request;
using Loan_Backend_Services;
using Loan_Backend_Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace Loan_Backend_API.Controllers
{
    [ApiController]
    [Route(SystemParameters.EndpointsPrefix)]
    [Authorize]
    public class LenderEmployeeController(ILenderEmployeeService lenderEmployeeService,
        IValidator<EmployeeRequestDto> employeeRequestValidator,
        IEmployeeRequestService employeeRequestService) : ControllerBase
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

        [HttpPost("getRequests")]
        [SwaggerOperation(Summary = "Get requests pending to be processed", Description = "Allow get all the pending request.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetRequests(long employeeId)
        {
            if (employeeId <= 0)
                return BadRequest(new { Message = "Invalid Employee ID." });

            try
            {
                var response = await employeeRequestService.GetAllEmployeeRequestsByEmployee(employeeId).ConfigureAwait(false);
                if (response.Count == 0)
                    return Ok(new { Message = "No Pending requests now." });
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Internal server error.", Details = ex.Message });
            }
        }
    }
}
