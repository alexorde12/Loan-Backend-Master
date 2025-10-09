using Loan_Backend_Models.Commons;
using Loan_Backend_Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Loan_Backend_API.Controllers
{
    [ApiController]
    [Route(SystemParameters.EndpointsPrefix)]
    [Authorize]
    public class LoanController(ILoanService loanService) : ControllerBase
    {
        [HttpPost("add")]
        public IActionResult Add()
        {
            // include validations and call to service
            return Ok(new { Message = "AddLoan endpoint reached." });
        }
    }
}
