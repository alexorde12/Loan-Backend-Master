using Loan_Backend_DataAccess.Helpers;
using Loan_Backend_Models.Dtos.Entities.Request;
using Loan_Backend_Models.Enums;
using Loan_Backend_Models.Schema;

namespace Loan_Backend_DataAccess.Mappers
{
    public static class EmployeeMapperExtension
    {
        public static LenderEmployee ToEmployeeDbModel(this EmployeeRequestDto request)
        {
            if (request == null)
                return null!;

            return new LenderEmployee
            {
                Name = request.Name,
                Lastname = request.Lastname,
                Address = request.Address,
                Phone = request.Phone,
                Email = request.Email,
                TotalCashAvalaible = 0,
                TotalProfitabiility = 0,
                Status = UserStatuses.Inactive.ToString(),
                CreatedDate = DateTime.Now,
                CreatedUser = AuditHelper.DefineAuditUser(request.User!),
                ModifiedDate = DateTime.Now,
                ModifiedUser = AuditHelper.DefineAuditUser(request.User!)
            };
        }
    }
}
