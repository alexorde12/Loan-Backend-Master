using Loan_Backend_DataAccess.Mappers;
using Loan_Backend_DataAccess.Repositories.Interfaces;
using Loan_Backend_Models.Commons;
using Loan_Backend_Models.Dtos.Entities.Request;
using Loan_Backend_Models.Dtos.Entities.Response;
using Loan_Backend_Models.Enums;
using Loan_Backend_Services.Interfaces;

namespace Loan_Backend_Services
{
    public class EmployeeRequestService(IEmployeeRequestRepository employeeRequestRepository,
        ILenderEmployeeRepository lenderEmployeeRepository) : IEmployeeRequestService
    {
        public async Task<EmployeeRequestResponseDto> AddEmployeeRequest(EmployeeRequestsDto request)
        {
            var employeeEntity = await lenderEmployeeRepository.GetById(request.EmployeeId);

            if (employeeEntity == null)
                return null!;

            var employeeRequestEntity = employeeEntity.ToEmployeeRequestDbModel();
            var savedEmployeeRequest = await employeeRequestRepository.Add(employeeRequestEntity);

            return new EmployeeRequestResponseDto
            {
                Id = savedEmployeeRequest.Id,
                Status = savedEmployeeRequest.Status,
                Response = savedEmployeeRequest.Response
            };
        }

        public async Task<List<EmployeeRequestResponseDto>> GetAllEmployeeRequestsByEmployee(long employeeId)
        {
            var requests = await employeeRequestRepository.GetAllByEmployee(employeeId);
            return [.. requests.Select(r => new EmployeeRequestResponseDto
            {
                Id = r.Id,
                Status = r.Status,
                Response = r.Response
            })];
        }

        public async Task<List<EmployeeRequestResponseDto>> GetAllEmployeeRequestsByLender(long lenderId)
        {
            var requests = await employeeRequestRepository.GetAllByLender(lenderId);
            return [.. requests.Select(r => new EmployeeRequestResponseDto
            {
                Id = r.Id,
                Status = r.Status,
                Response = r.Response
            })];
        }

        public async Task<EmployeeRequestResponseDto> GetEmployeeRequest(long requestId)
        {
            var entity = await employeeRequestRepository.GetById(requestId);
            if (entity == null)
                return null!;
            return new EmployeeRequestResponseDto
            {
                Id = entity.Id,
                Status = entity.Status,
                Response = entity.Response
            };
        }

        public async Task<EmployeeRequestResponseDto> UpdateEmployeeRequest(long requestId)
        {
            var requestToUpdate = await employeeRequestRepository.GetById(requestId);

            if (requestToUpdate == null)
                return null!;

            var employeeEntity = await lenderEmployeeRepository.GetById(requestToUpdate!.EmployeeId);

            if (employeeEntity == null)
                return null!;

            requestToUpdate.Status = UserStatuses.Active.ToString();
            requestToUpdate.Response = SystemParameters.EmployeeRequestProcessed;
            var updatedRequestEntity = await employeeRequestRepository.Update(requestToUpdate);

            employeeEntity.Status = UserStatuses.Active.ToString();
            await lenderEmployeeRepository.Update(employeeEntity);

            return new EmployeeRequestResponseDto
            {
                Id = updatedRequestEntity.Id,
                Status = updatedRequestEntity.Status,
                Response = updatedRequestEntity.Response
            };
        }
    }
}
