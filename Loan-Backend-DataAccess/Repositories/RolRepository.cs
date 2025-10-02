using Loan_Backend_DataAccess.Repositories.Interfaces.Auth;
using Loan_Backend_Models.Schema.Auth;
using Microsoft.EntityFrameworkCore;

namespace Loan_Backend_DataAccess.Repositories
{
    public class RolRepository(LoanAppContext context) : IRolRepository
    {
        public async Task<Rol> Add(Rol rol)
        {
            context.Roles.Add(rol);
            await context.SaveChangesAsync();
            return rol;
        }

        public async Task<IEnumerable<Rol>> GetAll()
        {
            return await context.Roles.ToListAsync();
        }

        public async Task<Rol?> GetById(long id)
        {
            return await context.Roles.FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<Rol> Update(Rol rol)
        {
            context.Roles.Update(rol);
            await context.SaveChangesAsync();
            return rol;
        }
    }
}
