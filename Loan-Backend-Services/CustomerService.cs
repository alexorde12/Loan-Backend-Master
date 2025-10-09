using Loan_Backend_DataAccess.Mappers;
using Loan_Backend_DataAccess.Repositories.Interfaces;
using Loan_Backend_Models.Dtos.Entities.Request;
using Loan_Backend_Models.Dtos.Entities.Response;
using Loan_Backend_Services.Interfaces;

namespace Loan_Backend_Services
{
    public class CustomerService(ICustomerRepository customerRepository) : ICustomerService
    {
        public async Task<CustomerResponseDto> AddCustomer(CustomerRequestDto request)
        {
            CustomerResponseDto response = null!;

            var customerSavedEntity = await customerRepository.Add(request.ToCustomerDbModel());

            if (customerSavedEntity != null)
            {
                response = new CustomerResponseDto
                {
                    Id = customerSavedEntity.Id,
                    Name = customerSavedEntity.Name,
                    Lastname = customerSavedEntity.Lastname
                };
                
            }
            return response;
        }
    }
}
