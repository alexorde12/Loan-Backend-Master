using Azure.Core;
using Loan_Backend_DataAccess.Helpers;
using Loan_Backend_Models.Commons;
using Loan_Backend_Models.Dtos.Entities.Response;
using Loan_Backend_Models.Enums;
using Loan_Backend_Models.Schema;

namespace Loan_Backend_DataAccess.Mappers
{
    public static class EmployeeRequestMapperExtension
    {
        public static EmployeeRequest ToEmployeeRequestDbModel(this LenderEmployee employee)
        {
            if (employee == null)
                return null!;

            return new EmployeeRequest
            {
                EmployeeId = employee.Id,
                LenderId = employee.Lender!.Id,
                Status = UserStatuses.Pending.ToString(),
                Response = SystemParameters.EmployeeRequestCreated,
                CreatedDate = DateTime.Now,
                CreatedUser = AuditHelper.DefineAuditUser(SystemParameters.DefaultUser),
                ModifiedDate = DateTime.Now,
                ModifiedUser = AuditHelper.DefineAuditUser(SystemParameters.DefaultUser)
            };
        }
    }
}
