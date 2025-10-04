using Loan_Backend_DataAccess.Repositories.Interfaces;
using Loan_Backend_Models.Schema;
using Microsoft.EntityFrameworkCore;

namespace Loan_Backend_DataAccess.Repositories
{
    public class CustomerRepository(LoanAppContext context) : ICustomerRepository
    {
        public async Task<Customer> Add(Customer customer)
        {
            context.Customers.Add(customer);
            await context.SaveChangesAsync();
            return customer;
        }

        public async Task<IEnumerable<Customer>> GetAll()
        {
            return await context.Customers
                .ToListAsync();
        }

        public async Task<Customer?> GetById(long id)
        {
            return await context.Customers
                .FindAsync(id);
        }

        public async Task<Customer> Update(Customer customer)
        {
            context.Customers.Update(customer);
            await context.SaveChangesAsync();
            return customer;
        }
    }
}
