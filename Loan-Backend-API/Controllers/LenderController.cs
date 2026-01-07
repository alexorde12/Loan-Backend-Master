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
        IValidator<LenderRequestDto> lenderRequestValidator,
        IValidator<EmployeeRequestDto> employeeRequestValidator,
        ILenderEmployeeService employeeService,
        IEmployeeRequestService employeeRequestService) : ControllerBase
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
                var username = User.FindFirst(System.Security.Claims.ClaimTypes.Name)?.Value;
                if (string.IsNullOrEmpty(username))
                    return Unauthorized(new { Message = "Unable to identify user from token." });

                var response = await lenderService.AddLender(request, username).ConfigureAwait(false);
                if (response == null)
                    return BadRequest(new { Message = "Unable to create lender." });
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Internal server error.", Details = ex.Message });
            }
        }

        [HttpPost("addEmployee")]
        [SwaggerOperation(Summary = "Create a new Employee By Lender or Company", Description = "Allow create a new Employee in the system with full information")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddEmployee([FromBody] EmployeeRequestDto request)
        {
            await employeeRequestValidator.ValidateAndThrowAsync(request).ConfigureAwait(false);

            try
            {
                var response = await employeeService.AddEmployeeByLender(request).ConfigureAwait(false);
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
        [SwaggerOperation(Summary = "Get pending requests to be processed", Description = "Allow get all the pending request in order to approve them.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetRequests(long lenderId)
        {
            if (lenderId <= 0)
                return BadRequest(new { Message = "Invalid lender ID." });

            try
            {
                var response = await employeeRequestService.GetAllEmployeeRequestsByLender(lenderId).ConfigureAwait(false);
                if (response.Count == 0)
                    return Ok(new { Message = "No Pending requests now." });
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Internal server error.", Details = ex.Message });
            }
        }

        [HttpPost("approveRequest")]
        [SwaggerOperation(Summary = "Approve pending requests", Description = "Allow process an employee request.")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ProcessRequest(long requestId)
        {
            if (requestId <= 0)
                return BadRequest(new { Message = "Invalid request ID." });

            try
            {
                var response = await employeeRequestService.UpdateEmployeeRequest(requestId).ConfigureAwait(false);
                if (response == null)
                    return BadRequest(new { Message = "Unable to update request." });
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Internal server error.", Details = ex.Message });
            }
        }
    }
}
