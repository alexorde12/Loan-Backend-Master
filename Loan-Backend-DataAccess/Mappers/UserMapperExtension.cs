using Loan_Backend_DataAccess.Helpers;
using Loan_Backend_Models.Dtos.Entities.Request;
using Loan_Backend_Models.Enums;
using Loan_Backend_Models.Schema;
using Loan_Backend_Models.Schema.Auth;

namespace Loan_Backend_DataAccess.Mappers
{
    public static class UserMapperExtension
    {
        public static User ToUserDbModel(this EmployeeRequestDto employeeRequestDto, Role role, LenderEmployee lenderEmployee)
        {
            return new User
            {
                Username = employeeRequestDto.Email,
                Password = employeeRequestDto.Password,
                Status = nameof(UserStatuses.Active),
                RolId = role.Id,
                Rol = role,
                LenderEmployeeId = lenderEmployee.Id,
                LenderEmployee = lenderEmployee,
                CreatedDate = DateTime.Now,
                CreatedUser = AuditHelper.DefineAuditUser(employeeRequestDto.User!),
                ModifiedDate = DateTime.Now,
                ModifiedUser = AuditHelper.DefineAuditUser(employeeRequestDto.User!)
            };
        }

        public static EmployeeRequestDto ToEmployeeRequestDtoModel(this User user)
        {
            return new EmployeeRequestDto
            {
                Name = user.LenderEmployee!.Name,
                Lastname = user.LenderEmployee.Lastname,
                Address = user.LenderEmployee.Address,
                Phone = user.LenderEmployee.Phone,
                Email = user.Username,
                Password = user.Password,
                TotalCashAvalaible = user.LenderEmployee.TotalCashAvalaible,
                Lender_Id = user.LenderEmployee.LenderId
            };
        }
    }
}
