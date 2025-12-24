using Loan_Backend_DataAccess.Helpers;
using Loan_Backend_Models.Dtos.Entities.Request;
using Loan_Backend_Models.Dtos.Transactions;
using Loan_Backend_Models.Enums;
using Loan_Backend_Models.Schema;
using Loan_Backend_Models.Schema.Auth;

namespace Loan_Backend_DataAccess.Mappers
{
    public static class UserMapperExtension
    {
        public static UserRequestDto ToUserRequestDtoModel(this User user)
        {
            return new UserRequestDto
            {
                Email = user.Username,
                Password = user.Password,
                Role = user.Rol?.Name,
                PersonalInfo = user.GetPersonalInfoDto()
            };
        }

        public static User ToUserDbModel(this EmployeeRequestDto employeeRequestDto, Role role, LenderEmployee lenderEmployee)
        {
            return new User
            {
                Username = employeeRequestDto.Email,
                Password = employeeRequestDto.Password!,
                Status = UserStatuses.Active.ToString(),
                Rol = role,
                LenderEmployee = lenderEmployee,
                CreatedDate = DateTime.Now,
                CreatedUser = AuditHelper.DefineAuditUser(employeeRequestDto.User!),
                ModifiedDate = DateTime.Now,
                ModifiedUser = AuditHelper.DefineAuditUser(employeeRequestDto.User!)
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

        private static PersonalInfoDto GetPersonalInfoDto(this User user)
        {
            if (user.LenderEmployee == null && user.Lender == null)
                return null!;

            string entityType = user.LenderEmployee != null ? "Lender Employee" : "Lender";
            bool isEmployee = user.LenderEmployee != null;

            return new PersonalInfoDto
            {
                RepresentativeName = !isEmployee ? user.Lender?.RepresentativeName : string.Empty,
                Name = isEmployee ? user.LenderEmployee?.Name : user.Lender?.Name,
                Lastname = isEmployee ? user.LenderEmployee?.Lastname : user.Lender?.LastName,
                Phone = isEmployee ? user.LenderEmployee?.Phone : user.Lender?.Phone,
                Address = isEmployee ? user.LenderEmployee?.Address : user.Lender?.Address,
                EntityType = entityType
            };
        }
    }
}
