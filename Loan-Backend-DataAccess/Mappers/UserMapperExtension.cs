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

        public static UserRequestDto ToUserRequestDtoModel(this User user)
        {
            return new UserRequestDto
            {
                Email = user.Username,
                Password = user.Password,
                Role = user.Rol?.Name
            };
        }

        public static User ToUserDbModel(this UserRequestDto request, Role role)
        {
            if (request == null)
                return null!;

            return new User
            {
                Username = request.Email,
                Password = request.Password,
                Status = UserStatuses.Active.ToString(),
                Rol = role,
                CreatedDate = DateTime.Now,
                CreatedUser = AuditHelper.DefineAuditUser(request.User!),
                ModifiedDate = DateTime.Now,
                ModifiedUser = AuditHelper.DefineAuditUser(request.User!)
            };
        }
    }
}
