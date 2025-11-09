using Loan_Backend_DataAccess.Mappers;
using Loan_Backend_DataAccess.Repositories.Interfaces;
using Loan_Backend_DataAccess.Repositories.Interfaces.Auth;
using Loan_Backend_Models.Commons;
using Loan_Backend_Models.Dtos.Entities.Request;
using Loan_Backend_Models.Dtos.Entities.Response;
using Loan_Backend_Models.Schema.Auth;
using Loan_Backend_Services.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace Loan_Backend_Services
{
    public class LenderEmployeeService(ILenderEmployeeRepository lenderEmployeeRepository,
        IUserRepository userRepository,
        IRolRepository roleRepository,
        IPasswordHasher<EmployeeRequestDto> passwordHasher,
        ILenderRepository lenderRepository,
        IEmployeeRequestService employeeRequestService) : ILenderEmployeeService
    {
        public async Task<PartialEmployeeResponseDto> AddPartialEmployee(EmployeeRequestDto request)
        {
            PartialEmployeeResponseDto response = null!;
            var userToProcess = await userRepository.Get(request.Email);
            Role? rolToAssign = await roleRepository.GetById(SystemParameters.EmployeeRoleId);

            userToProcess!.Rol = rolToAssign;
            userToProcess = await userRepository.Update(userToProcess);

            var lenderRelated = await lenderRepository.GetById(request.LenderId);
            var employeeEntity = request.ToEmployeeDbModel(false, lenderRelated!);
            employeeEntity.User = userToProcess;
            var employeeSavedEntity = await lenderEmployeeRepository.Add(employeeEntity);

            var employeeRequestSavedEntity = await employeeRequestService.AddEmployeeRequest(new EmployeeRequestsDto { EmployeeId = employeeSavedEntity.Id });

            if (employeeSavedEntity != null && employeeRequestSavedEntity != null)
            {
                response = new PartialEmployeeResponseDto
                {
                    Name = employeeSavedEntity.Name,
                    Lastname = employeeSavedEntity.Lastname,
                    Username = userToProcess.Username,
                    Role = userToProcess.Rol!.Name,
                    Status = userToProcess.Status,
                    EmployeeRequestId = employeeRequestSavedEntity.Id,
                    EmployeeRequestStatus = employeeRequestSavedEntity.Status,
                    EmployeeRequestResponse = employeeRequestSavedEntity.Response
                };
            }

            return response;
        }

        public async Task<EmployeeResponseDto> AddEmployeeByLender(EmployeeRequestDto request)
        {
            EmployeeResponseDto response = null!;

            var lenderRelated = await lenderRepository.GetById(request.LenderId);
            var employeeEntity = request.ToEmployeeDbModel(true, lenderRelated!);
            var employeeSavedEntity = await lenderEmployeeRepository.Add(employeeEntity);

            var userToProcess = await userRepository.Get(request.Email);
            Role? rolToAssign = await roleRepository.GetById(SystemParameters.EmployeeRoleId);
            if (userToProcess == null)
            {
                string hashedPassword = passwordHasher.HashPassword(request, request.Password);
                request.Password = hashedPassword;
                var userEntity = request.ToUserDbModel(rolToAssign!, employeeEntity!);
                userToProcess = await userRepository.Add(userEntity);
            }
            else
            {
                userToProcess.Rol = rolToAssign;
                userToProcess = await userRepository.Update(userToProcess);
            }

            if (employeeSavedEntity != null)
            {
                response = new EmployeeResponseDto
                {
                    Id = employeeSavedEntity.Id,
                    Name = employeeSavedEntity.Name,
                    Lastname = employeeSavedEntity.Lastname,
                    Username = userToProcess.Username,
                    Role = userToProcess.Rol!.Name
                };
            }
            return response;
        }
    }
}
