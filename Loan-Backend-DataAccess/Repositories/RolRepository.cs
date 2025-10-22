using Loan_Backend_DataAccess.Repositories.Interfaces.Auth;
using Loan_Backend_Models.Schema.Auth;
using Microsoft.EntityFrameworkCore;

namespace Loan_Backend_DataAccess.Repositories
{
    public class RolRepository(LoanAppContext context) : IRolRepository
    {
        public async Task<Role> Add(Role rol)
        {
            context.Roles.Add(rol);
            await context.SaveChangesAsync();
            return rol;
        }

        public async Task<IEnumerable<Role>> GetAll()
        {
            return await context.Roles.ToListAsync();
        }

        public async Task<Role?> GetById(long id)
        {
            return await context.Roles.FindAsync(id);
        }

        public async Task<Role> Update(Role rol)
        {
            context.Roles.Update(rol);
            await context.SaveChangesAsync();
            return rol;
        }
    }
}
