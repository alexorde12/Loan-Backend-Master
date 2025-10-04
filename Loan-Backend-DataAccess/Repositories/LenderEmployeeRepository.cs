using Loan_Backend_DataAccess.Repositories.Interfaces;
using Loan_Backend_Models.Schema;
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
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<LenderEmployee> Update(LenderEmployee lenderEmployee)
        {
            context.LenderEmployees.Add(lenderEmployee);
            await context.SaveChangesAsync();
            return lenderEmployee;
        }
    }
}
