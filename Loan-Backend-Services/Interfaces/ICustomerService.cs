using Loan_Backend_Models.Dtos.Entities.Request;
using Loan_Backend_Models.Dtos.Entities.Response;

namespace Loan_Backend_Services.Interfaces
{
    public interface ICustomerService
    {
        Task<CustomerResponseDto> AddCustomer(CustomerRequestDto request);
    }
}
