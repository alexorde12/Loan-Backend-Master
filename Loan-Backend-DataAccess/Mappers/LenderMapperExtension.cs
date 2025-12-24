using Loan_Backend_DataAccess.Helpers;
using Loan_Backend_Models.Dtos.Entities.Request;
using Loan_Backend_Models.Schema;
using Loan_Backend_Models.Schema.Auth;

namespace Loan_Backend_DataAccess.Mappers
{
    public static class LenderMapperExtension
    {
        public static Lender ToLenderDbModel(this LenderRequestDto lenderRequest, User userInfo)
        {
            if (lenderRequest == null || userInfo == null)
                return null!;

            return new Lender
            {
                RepresentativeName = lenderRequest.RepresentativeName,
                Name = lenderRequest.Name,
                LastName = lenderRequest.Lastname,
                Phone = lenderRequest.Phone,
                User = userInfo,
                CreatedDate = DateTime.Now,
                CreatedUser = AuditHelper.DefineAuditUser(lenderRequest.Username!),
                ModifiedDate = DateTime.Now,
                ModifiedUser = AuditHelper.DefineAuditUser(lenderRequest.Username!)
            };
        }
    }
}
