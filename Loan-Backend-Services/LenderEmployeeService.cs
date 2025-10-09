using Loan_Backend_DataAccess.Mappers;
using Loan_Backend_DataAccess.Repositories.Interfaces;
using Loan_Backend_Models.Dtos.Entities.Request;
using Loan_Backend_Models.Dtos.Entities.Response;
using Loan_Backend_Services.Interfaces;

namespace Loan_Backend_Services
{
    public class LenderEmployeeService(ILenderEmployeeRepository lenderEmployeeRepository,
        ILenderRepository lenderRepository) : ILenderEmployeeService
    {
        public async Task<EmployeeResponseDto> AddEmployee(EmployeeRequestDto request)
        {
            EmployeeResponseDto response = null!;

            var lender = await lenderRepository.GetById(request.Lender_Id);
            var lenderSavedEntity = await lenderEmployeeRepository.Add(request.ToEmployeeDbModel(lender));

            if (lenderSavedEntity != null)
            {
                response = new EmployeeResponseDto
                {
                    Id = lenderSavedEntity.Id,
                    Name = lenderSavedEntity.Name,
                    Lastname = lenderSavedEntity.Lastname
                };
            }
            return response;
        }
    }
}
