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
    public class PaymentController(IPaymentService paymentService,
        IValidator<PaymentRequestDto> paymentRequestValidator) : ControllerBase
    {
        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] PaymentRequestDto model)
        {
            await paymentRequestValidator.ValidateAndThrowAsync(model).ConfigureAwait(false);

            try
            {
                var response = await paymentService.AddPayment(model).ConfigureAwait(false);

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Internal server error.", Details = ex.Message });
            }
        }
    }
}
