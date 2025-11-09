using Loan_Backend_Models.Dtos.Entities.Request;
using Loan_Backend_Models.Dtos.Entities.Response;

namespace Loan_Backend_Services.Interfaces
{
    public interface IEmployeeRequestService
    {
        Task<EmployeeRequestResponseDto> AddEmployeeRequest(EmployeeRequestsDto request);
        Task<EmployeeRequestResponseDto> UpdateEmployeeRequest(long requestId);
        Task<EmployeeRequestResponseDto> GetEmployeeRequest(long requestId);
        Task<List<EmployeeRequestResponseDto>> GetAllEmployeeRequestsByEmployee(long employeeId);
        Task<List<EmployeeRequestResponseDto>> GetAllEmployeeRequestsByLender(long lenderId);
    }
}
