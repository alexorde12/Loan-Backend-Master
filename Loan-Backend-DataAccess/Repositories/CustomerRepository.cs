using Loan_Backend_DataAccess.Repositories.Interfaces;
using Loan_Backend_Models.Schema;
using Loan_Backend_Models.Schema.Auth;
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
            _ = await context.Customers
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == customer.Id) ?? throw new KeyNotFoundException($"Customer with ID {customer.Id} not found.");

            context.Customers.Attach(customer);
            context.Entry(customer).State = EntityState.Modified;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException(
                    "An error ocurred saving changes in database.", ex);
            }

            return customer;
        }
    }
}
