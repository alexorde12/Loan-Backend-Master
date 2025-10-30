using Loan_Backend_DataAccess.Mappers;
using Loan_Backend_DataAccess.Repositories.Interfaces;
using Loan_Backend_DataAccess.Repositories.Interfaces.Auth;
using Loan_Backend_Models.Commons;
using Loan_Backend_Models.Dtos.Entities.Request;
using Loan_Backend_Models.Dtos.Entities.Response;
using Loan_Backend_Services.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace Loan_Backend_Services
{
    public class LenderEmployeeService(ILenderEmployeeRepository lenderEmployeeRepository,
        ILenderRepository lenderRepository,
        IUserRepository userRepository,
        IRolRepository roleRepository,
        IPasswordHasher<EmployeeRequestDto> passwordHasher) : ILenderEmployeeService
    {
        public async Task<EmployeeResponseDto> AddEmployee(EmployeeRequestDto request)
        {
            EmployeeResponseDto response = null!;

            var lender = await lenderRepository.GetById(request.Lender_Id);
            var employeeEntity = request.ToEmployeeDbModel(lender!);
            var lenderSavedEntity = await lenderEmployeeRepository.Add(employeeEntity);

            var roleEntity = await roleRepository.GetById(SystemParameters.EmployeeRoleId);
            string hashedPassword = passwordHasher.HashPassword(request, request.Password);
            request.Password = hashedPassword;
            var userEntity = request.ToUserDbModel(roleEntity!, employeeEntity!);

            var userSavedEntity = await userRepository.Add(userEntity);

            if (lenderSavedEntity != null)
            {
                response = new EmployeeResponseDto
                {
                    Id = lenderSavedEntity.Id,
                    Name = lenderSavedEntity.Name,
                    Lastname = lenderSavedEntity.Lastname,
                    Username = userSavedEntity.Username,
                    Role = roleEntity!.Name
                };
            }
            return response;
        }
    }
}
