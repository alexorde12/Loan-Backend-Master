using Loan_Backend_DataAccess.Helpers;
using Loan_Backend_Models.Dtos.Entities.Request;
using Loan_Backend_Models.Schema;

namespace Loan_Backend_DataAccess.Mappers
{
    public static class EmployeeMapperExtension
    {
        public static LenderEmployee ToEmployeeDbModel(this EmployeeRequestDto request, Lender lender)
        {
            if (request == null || lender == null)
                return null!;

            return new LenderEmployee
            {
                Name = request.Name,
                Lastname = request.Lastname,
                Address = request.Address,
                Phone = request.Phone,
                Email = request.Email,
                TotalCashAvalaible = request.TotalCashAvalaible,
                TotalProfitabiility = 0,
                Lender_Id = request.Lender_Id,
                Lender = lender,
                CreatedDate = DateTime.Now,
                CreatedUser = AuditHelper.DefineAuditUser(request.User!),
                ModifiedDate = DateTime.Now,
                ModifiedUser = AuditHelper.DefineAuditUser(request.User!)
            };
        }
    }
}
