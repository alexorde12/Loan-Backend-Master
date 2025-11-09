using Loan_Backend_DataAccess.Repositories.Interfaces;
using Loan_Backend_Models.Schema;
using Loan_Backend_Models.Schema.Auth;
using Microsoft.EntityFrameworkCore;

namespace Loan_Backend_DataAccess.Repositories
{
    public class LenderEmployeeRepository(LoanAppContext context) : ILenderEmployeeRepository
    {
        public async Task<LenderEmployee> Add(LenderEmployee lenderEmployee)
        {
            context.LenderEmployees.Add(lenderEmployee);
            await context.SaveChangesAsync();
            return lenderEmployee;
        }

        public async Task<IEnumerable<LenderEmployee>> GetAll()
        {
            return await context.LenderEmployees
                .Include(x => x.User)
                .ToListAsync();
        }

        public async Task<LenderEmployee?> GetById(long id)
        {
            return await context.LenderEmployees
                .Include(x => x.User)
                .Include(x => x.Lender)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<LenderEmployee> Update(LenderEmployee lenderEmployee)
        {
            _ = await context.LenderEmployees
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == lenderEmployee.Id) ?? throw new KeyNotFoundException($"Employee with ID {lenderEmployee.Id} not found.");

            context.LenderEmployees.Attach(lenderEmployee);
            context.Entry(lenderEmployee).State = EntityState.Modified;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException(
                    "An error ocurred saving changes in database.", ex);
            }

            return lenderEmployee;
        }
    }
}
