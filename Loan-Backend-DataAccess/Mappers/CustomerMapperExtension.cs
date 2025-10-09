using Loan_Backend_DataAccess.Helpers;
using Loan_Backend_Models.Dtos;
using Loan_Backend_Models.Dtos.Entities.Request;
using Loan_Backend_Models.Schema;

namespace Loan_Backend_DataAccess.Mappers
{
    public static class CustomerMapperExtension
    {
        public static Customer ToCustomerDbModel(this CustomerRequestDto customer) 
        {
            if (customer == null)
                return null!;

            return new Customer
            {
                Name = customer.Name,
                Lastname = customer.Lastname,
                Address = customer.Address,
                Phone = customer.Phone,
                Email = customer.Email,
                CreatedDate = DateTime.Now,
                CreatedUser = AuditHelper.DefineAuditUser(customer.User!),
                ModifiedDate = DateTime.Now,
                ModifiedUser = AuditHelper.DefineAuditUser(customer.User!)
            };
        }
    }
}
